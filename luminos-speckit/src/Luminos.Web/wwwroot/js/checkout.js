const { createApp, ref, computed, onMounted } = Vue;
createApp({
    setup() {
        const cart = ref({ items: [], totalAmount: 0 });
        const form = ref({ recipientName: '', recipientPhone: '', shippingAddress: '' });
        const error = ref('');
        const loading = ref(false);

        onMounted(async () => {
            const res = await fetch('/api/cart', { headers: { 'Accept': 'application/json' } });
            if (res.ok) cart.value = await res.json();
        });

        const submit = async () => {
            if (!form.value.recipientName || !form.value.recipientPhone || !form.value.shippingAddress) {
                error.value = '請填寫所有收件資訊';
                return;
            }
            loading.value = true;
            error.value = '';
            try {
                const res = await fetch('/api/orders', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json', 'Accept': 'application/json' },
                    body: JSON.stringify(form.value)
                });
                if (res.ok) {
                    const data = await res.json();
                    window.location.href = `/account/orders/${data.orderId}`;
                } else {
                    const err = await res.json();
                    error.value = err.error || '結帳失敗，請稍後再試';
                }
            } catch (e) {
                error.value = '網路錯誤，請稍後再試';
            } finally {
                loading.value = false;
            }
        };

        return { cart, form, error, loading, submit };
    },
    template: `
        <div>
            <h2 class="text-xl font-bold mb-4">購物車摘要</h2>
            <table class="table w-full mb-6">
                <thead><tr><th>商品</th><th>單價</th><th>數量</th><th>小計</th></tr></thead>
                <tbody>
                    <tr v-for="item in cart.items" :key="item.id">
                        <td>{{ item.productName }}</td>
                        <td>NT$ {{ item.unitPrice.toLocaleString() }}</td>
                        <td>{{ item.quantity }}</td>
                        <td>NT$ {{ item.subtotal.toLocaleString() }}</td>
                    </tr>
                </tbody>
                <tfoot><tr><th colspan="3" class="text-right">合計</th><th>NT$ {{ cart.totalAmount?.toLocaleString() }}</th></tr></tfoot>
            </table>

            <h2 class="text-xl font-bold mb-4">收件資訊</h2>
            <div class="form-control mb-3">
                <label class="label">收件人姓名</label>
                <input v-model="form.recipientName" type="text" class="input input-bordered" />
            </div>
            <div class="form-control mb-3">
                <label class="label">聯絡電話</label>
                <input v-model="form.recipientPhone" type="text" class="input input-bordered" />
            </div>
            <div class="form-control mb-6">
                <label class="label">收件地址</label>
                <input v-model="form.shippingAddress" type="text" class="input input-bordered" />
            </div>

            <p v-if="error" class="text-error mb-4">{{ error }}</p>
            <button @click="submit" :disabled="loading" class="btn btn-primary btn-wide">
                {{ loading ? '處理中...' : '確認結帳' }}
            </button>
        </div>
    `
}).mount('#checkout-app');
