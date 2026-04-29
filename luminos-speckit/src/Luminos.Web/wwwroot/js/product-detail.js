const { createApp, ref } = Vue;
createApp({
    setup() {
        const quantity = ref(1);
        const message = ref('');
        const isLoggedIn = document.getElementById('product-detail-app')?.dataset.loggedIn === 'true';
        const productId = parseInt(document.getElementById('product-detail-app')?.dataset.productId);
        const returnUrl = window.location.pathname;

        const addToCart = async () => {
            if (!isLoggedIn) {
                window.location.href = `/account/login?returnUrl=${encodeURIComponent(returnUrl)}`;
                return;
            }
            try {
                const res = await fetch('/api/cart/items', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json', 'Accept': 'application/json', 'RequestVerificationToken': document.querySelector('meta[name="csrf-token"]')?.content ?? '' },
                    body: JSON.stringify({ productId, quantity: quantity.value })
                });
                if (res.ok) {
                    message.value = '已加入購物車！';
                    // 更新 Header icon
                    const cartRes = await fetch('/api/cart', { headers: { 'Accept': 'application/json' } });
                    if (cartRes.ok) {
                        const data = await cartRes.json();
                        // 觸發 cart-icon 更新（簡單方式：reload icon data）
                        const event = new CustomEvent('cart-updated', { detail: { count: data.totalItems } });
                        document.dispatchEvent(event);
                    }
                    setTimeout(() => message.value = '', 2000);
                } else {
                    const err = await res.json();
                    message.value = err.error || '加入失敗';
                }
            } catch (e) { message.value = '加入失敗，請稍後再試'; }
        };

        return { quantity, message, addToCart };
    },
    template: `
        <div>
            <div class="flex items-center gap-4 mb-4">
                <label class="text-sm">數量：</label>
                <input type="number" v-model.number="quantity" min="1" max="99" class="input input-bordered w-24" />
            </div>
            <button @click="addToCart" class="btn btn-primary btn-wide">加入購物車</button>
            <p v-if="message" class="text-success mt-2">{{ message }}</p>
        </div>
    `
}).mount('#product-detail-app');
