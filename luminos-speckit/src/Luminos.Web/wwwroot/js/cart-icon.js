const { createApp, ref, onMounted } = Vue;
createApp({
    setup() {
        const count = ref(0);
        onMounted(async () => {
            try {
                const res = await fetch('/api/cart', { headers: { 'Accept': 'application/json' } });
                if (res.ok) {
                    const data = await res.json();
                    count.value = data.totalItems;
                }
            } catch (e) { /* 未登入時靜默失敗 */ }
        });
        return { count };
    },
    template: `
        <a href="/checkout" class="indicator btn btn-ghost btn-circle">
            <span v-if="count > 0" class="badge badge-primary badge-sm indicator-item">{{ count }}</span>
            <svg xmlns="http://www.w3.org/2000/svg" class="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 3h2l.4 2M7 13h10l4-8H5.4M7 13L5.4 5M7 13l-2.293 2.293c-.63.63-.184 1.707.707 1.707H17m0 0a2 2 0 100 4 2 2 0 000-4zm-8 2a2 2 0 11-4 0 2 2 0 014 0z" />
            </svg>
        </a>
    `
}).mount('#cart-icon');
