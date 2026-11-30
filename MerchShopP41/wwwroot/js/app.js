"use strict";

class ApiError extends Error {
    constructor(status, message) {
        super(message);
        this.status = status;
    }
}

class ApiClient {
    constructor(baseUrl) { this.baseUrl = baseUrl; }

    async #request(method, url, body) {
        const options = { method, headers: {} };
        if (body !== undefined) {
            options.headers["Content-Type"] = "application/json";
            options.body = JSON.stringify(body);
        }
        const res = await fetch(this.baseUrl + url, options);
        if (!res.ok) {
            let text = "";
            try { text = await res.text(); } catch { }
            throw new ApiError(res.status, ApiClient.#message(res.status, text));
        }
        const type = res.headers.get("content-type") || "";
        return type.includes("json") ? res.json() : null;
    }

    static #message(status, text) {
        if (text) {
            try {
                const data = JSON.parse(text);
                if (Array.isArray(data)) return data.map(e => e.errorMessage || e.ErrorMessage).filter(Boolean).join("; ");
                if (typeof data === "string") return data;
            } catch { return text; }
        }
        return status === 404 ? "Не знайдено" : "Помилка сервера: " + status;
    }

    getProducts() { return this.#request("GET", "/products"); }
    getProduct(id) { return this.#request("GET", "/products/" + id); }

    createOrder() { return this.#request("POST", "/orders"); }
    getOrder(id) { return this.#request("GET", "/orders/" + id); }
    addOrderItem(orderId, productId, quantity) {
        return this.#request("POST", `/orders/${orderId}/items/add`, { productId, quantity });
    }
    subtractOrderItem(orderId, productId, quantity) {
        return this.#request("POST", `/orders/${orderId}/items/subtract`, { productId, quantity: -Math.abs(quantity) });
    }
    checkoutOrder(orderId) {
        return this.#request("POST", `/orders/${orderId}/checkout`);
    }
    removeOrderItem(orderId, productId) {
        return this.#request("DELETE", `/orders/${orderId}/items/${productId}`);
    }
}

class Cart {
    #key = "merch-order-id";
    #api;
    #orderId = null;
    #order = { items: [], totalAmount: 0 };

    constructor(api) {
        this.#api = api;
        const saved = Number(localStorage.getItem(this.#key));
        this.#orderId = saved > 0 ? saved : null;
    }

    get items() { return this.#order.items; }
    get total() { return this.#order.totalAmount; }
    get count() { return this.items.reduce((s, i) => s + i.quantity, 0); }

    async #ensureOrder() {
        if (this.#orderId) return this.#orderId;
        this.#orderId = await this.#api.createOrder();
        localStorage.setItem(this.#key, this.#orderId);
        return this.#orderId;
    }

    #resetOrder() {
        this.#orderId = null;
        this.#order = { items: [], totalAmount: 0 };
        localStorage.removeItem(this.#key);
    }

    async refresh() {
        if (!this.#orderId) return;
        try {
            const order = await this.#api.getOrder(this.#orderId);
            if (order.status === "Placed") this.#resetOrder();
            else this.#order = order;
        } catch (e) {
            if (e.status === 404) this.#resetOrder();
            else throw e;
        }
    }

    async add(productId, quantity = 1) {
        const id = await this.#ensureOrder();
        try {
            await this.#api.addOrderItem(id, productId, quantity);
        } catch (e) {
            if (e.status === 404 || e.status === 409) {
                this.#resetOrder();
                const newId = await this.#ensureOrder();
                await this.#api.addOrderItem(newId, productId, quantity);
            } else throw e;
        }
        await this.refresh();
    }

    async subtract(productId, quantity = 1) {
        if (!this.#orderId) return;
        await this.#api.subtractOrderItem(this.#orderId, productId, quantity);
        await this.refresh();
    }

    async checkout() {
        if (!this.#orderId) return;
        await this.#api.checkoutOrder(this.#orderId);
        this.#resetOrder();
    }

    async remove(productId) {
        if (!this.#orderId) return;
        await this.#api.removeOrderItem(this.#orderId, productId);
        await this.refresh();
    }
}

const Format = {
    price: v => new Intl.NumberFormat("uk-UA", { style: "currency", currency: "UAH" }).format(v),
    icon(name) {
        const n = name.toLowerCase();
        if (n.includes("худі")) return "🧥";
        if (n.includes("футболк")) return "👕";
        if (n.includes("наліп")) return "🏷️";
        if (n.includes("килим")) return "🖱️";
        return "🎁";
    },
    escape(s) {
        const d = document.createElement("div");
        d.textContent = s;
        return d.innerHTML;
    }
};

class ShopApp {
    constructor(api, cart) {
        this.api = api;
        this.cart = cart;
        this.catalogEl = document.getElementById("catalog");
        this.overlay = document.getElementById("overlay");
        this.modal = document.getElementById("modal");
        this.countEl = document.getElementById("cartCount");
        this.products = [];
    }

    async init() {
        document.getElementById("cartBtn").addEventListener("click", () => this.showCart());
        this.overlay.addEventListener("click", e => { if (e.target === this.overlay) this.closeModal(); });
        this.updateBadge();
        await Promise.all([
            this.loadCatalog(),
            this.cart.refresh().then(() => this.updateBadge()).catch(() => { })
        ]);
    }

    async loadCatalog() {
        this.catalogEl.innerHTML = '<div class="status">Завантаження...</div>';
        try {
            this.products = await this.api.getProducts();
            this.renderCatalog();
        } catch (e) {
            this.catalogEl.innerHTML = `<div class="status error">Не вдалося завантажити каталог: ${Format.escape(e.message)}</div>`;
        }
    }

    renderCatalog() {
        this.catalogEl.innerHTML = "";
        if (!this.products.length) {
            this.catalogEl.innerHTML = '<div class="status">Товарів поки немає</div>';
            return;
        }
        this.products.forEach(p => this.catalogEl.appendChild(this.createCard(p)));
    }

    createCard(p) {
        const card = document.createElement("article");
        card.className = "card";
        card.innerHTML = `
            <div class="thumb">${Format.icon(p.name)}</div>
            <div class="info">
                <div class="name">${Format.escape(p.name)}</div>
                <div class="price">${Format.price(p.price)}</div>
                <button class="btn">До кошика</button>
            </div>`;
        card.querySelector(".thumb").addEventListener("click", () => this.showProduct(p.id));
        card.querySelector(".name").addEventListener("click", () => this.showProduct(p.id));
        card.querySelector(".btn").addEventListener("click", () => this.addToCart(p.id));
        return card;
    }

    async addToCart(productId) {
        try {
            await this.cart.add(productId);
            this.updateBadge();
        } catch (e) {
            alert("Не вдалося додати товар: " + e.message);
        }
    }

    async showProduct(id) {
        this.openModal('<div class="status">Завантаження...</div>');
        try {
            const p = await this.api.getProduct(id);
            this.modal.innerHTML = `
                <div class="big">${Format.icon(p.name)}</div>
                <h2>${Format.escape(p.name)}</h2>
                <div class="total"><span>Ціна</span><span>${Format.price(p.price)}</span></div>
                <div class="actions">
                    <button class="btn ghost" data-close>Закрити</button>
                    <button class="btn" data-add>До кошика</button>
                </div>`;
            this.modal.querySelector("[data-close]").onclick = () => this.closeModal();
            this.modal.querySelector("[data-add]").onclick = async () => { await this.addToCart(p.id); this.closeModal(); };
        } catch (e) {
            this.modal.innerHTML = `<div class="status error">${Format.escape(e.message)}</div>
                <div class="actions"><button class="btn ghost" data-close>Закрити</button></div>`;
            this.modal.querySelector("[data-close]").onclick = () => this.closeModal();
        }
    }

    async showCart() {
        this.openModal('<div class="status">Завантаження...</div>');
        try {
            await this.cart.refresh();
            this.updateBadge();
        } catch (e) {
            this.modal.innerHTML = `<div class="status error">${Format.escape(e.message)}</div>
                <div class="actions"><button class="btn ghost" data-close>Закрити</button></div>`;
            this.modal.querySelector("[data-close]").onclick = () => this.closeModal();
            return;
        }
        this.renderCart();
    }

    renderCart() {
        const items = this.cart.items;
        if (!items.length) {
            this.openModal(`<h2>Кошик</h2><div class="status">Кошик порожній</div>
                <div class="actions"><button class="btn ghost" data-close>Закрити</button></div>`);
            this.modal.querySelector("[data-close]").onclick = () => this.closeModal();
            return;
        }
        this.openModal(`<h2>Кошик</h2>
            ${items.map(i => `
                <div class="row">
                    <div>${Format.escape(i.productName)}<br><small>${Format.price(i.price)} × ${i.quantity} = ${Format.price(i.totalPrice)}</small></div>
                    <div class="qty">
                        <button data-sub="${i.productId}" title="Зменшити">−</button>
                        <span>${i.quantity} шт.</span>
                        <button data-add="${i.productId}" title="Збільшити">+</button>
                        <button class="remove" title="Видалити з кошика" data-remove="${i.productId}">🗑</button>
                    </div>
                </div>`).join("")}
            <div class="total"><span>Разом</span><span>${Format.price(this.cart.total)}</span></div>
            <div class="actions">
                <button class="btn ghost" data-close>Закрити</button>
                <button class="btn" data-checkout>Оформити</button>
            </div>`);
        this.modal.querySelector("[data-checkout]").onclick = async () => {
            try {
                await this.cart.checkout();
                this.updateBadge();
                this.openModal(`<h2>Дякуємо!</h2><div class="status">Замовлення оформлено</div>
                    <div class="actions"><button class="btn ghost" data-close>Закрити</button></div>`);
                this.modal.querySelector("[data-close]").onclick = () => this.closeModal();
            } catch (e) {
                alert("Не вдалося оформити замовлення: " + e.message);
            }
        };
        const change = (attr, action) => this.modal.querySelectorAll(`[${attr}]`).forEach(b =>
            b.onclick = async () => {
                b.disabled = true;
                try {
                    await action(+b.getAttribute(attr));
                    this.updateBadge();
                    this.renderCart();
                } catch (e) {
                    alert("Помилка: " + e.message);
                    b.disabled = false;
                }
            });
        change("data-sub", id => this.cart.subtract(id));
        change("data-add", id => this.cart.add(id));
        change("data-remove", id => this.cart.remove(id));
        this.modal.querySelector("[data-close]").onclick = () => this.closeModal();
    }

    openModal(html) { this.modal.innerHTML = html; this.overlay.classList.add("open"); }
    closeModal() { this.overlay.classList.remove("open"); }
    updateBadge() { this.countEl.textContent = this.cart.count; }
}

const api = new ApiClient("/api");
new ShopApp(api, new Cart(api)).init();
