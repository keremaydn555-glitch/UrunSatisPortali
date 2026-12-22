// ÜST MENÜ SEPET VE FAVORİ SAYAÇLARINI GÜNCELLE
function refreshNavCounters() {
    fetch('/Cart/Summary')
        .then(r => r.json())
        .then(data => {
            const cartBadge = document.getElementById('navCartBadge');
            if (cartBadge) {
                cartBadge.textContent = data.cartCount;
            }
            const favBadge = document.getElementById('navFavBadge');
            if (favBadge) {
                favBadge.textContent = data.favCount;
            }
        })
        .catch(() => {});
}

// MAĞAZA BİLDİRİM TOAST GÖSTERİMİ
function showStoreToast(title, message, variant = 'dark') {
    const container = document.getElementById('storeToastContainer');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = `toast align-items-center text-bg-${variant} border-0 show shadow-lg mb-2`;
    toast.setAttribute('role', 'alert');
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                <div class="fw-bold">${title}</div>
                <div class="small">${message}</div>
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" onclick="this.closest('.toast').remove()"></button>
        </div>`;
    container.appendChild(toast);
    setTimeout(() => toast.remove(), 4500);
}

// AJAX İLE SAYFA YENİLENMEDEN SEPETE EKLEME
function addToCartAjax(productId, quantity = 1, btnEl = null) {
    let originalHtml = '';
    if (btnEl) {
        originalHtml = btnEl.innerHTML;
        btnEl.disabled = true;
        btnEl.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>Ekleniyor';
    }

    fetch(`/Cart/AddToCartAjax?productId=${productId}&quantity=${quantity}`, { method: 'POST' })
        .then(r => r.json())
        .then(data => {
            if (data.success) {
                const cartBadge = document.getElementById('navCartBadge');
                if (cartBadge) cartBadge.textContent = data.cartCount;
                showStoreToast('Sepete Eklendi', data.message, 'success');
            } else {
                showStoreToast('Bilgi', data.message, 'warning');
            }
        })
        .catch(() => showStoreToast('Hata', 'İşlem sırasında bir hata oluştu.', 'danger'))
        .finally(() => {
            if (btnEl) {
                setTimeout(() => {
                    btnEl.disabled = false;
                    btnEl.innerHTML = originalHtml;
                }, 350);
            }
        });
}

// AJAX İLE FAVORİLERE EKLE / ÇIKAR
function toggleFavoriteAjax(productId, btnEl) {
    if (btnEl && btnEl.dataset.busy === '1') return;
    if (btnEl) {
        btnEl.dataset.busy = '1';
        btnEl.disabled = true;
    }

    fetch(`/Favorite/Toggle?productId=${productId}`, { method: 'POST' })
        .then(r => {
            if (r.redirected && r.url.includes('/Account/Login')) {
                window.location.href = '/Account/Login';
                return null;
            }
            return r.json();
        })
        .then(data => {
            if (!data) return;
            if (data.requireLogin) {
                window.location.href = '/Account/Login';
                return;
            }
            if (data.success) {
                if (btnEl) {
                    btnEl.classList.toggle('active', data.isFavorite);
                    const icon = btnEl.querySelector('i');
                    if (icon) {
                        icon.className = data.isFavorite ? 'bi bi-heart-fill text-danger' : 'bi bi-heart';
                    }
                }
                const favBadge = document.getElementById('navFavBadge');
                if (favBadge) favBadge.textContent = data.favoriteCount;
                showStoreToast('Favorilerim', data.message, data.isFavorite ? 'danger' : 'secondary');
            }
        })
        .catch(() => {})
        .finally(() => {
            if (btnEl) {
                btnEl.dataset.busy = '0';
                btnEl.disabled = false;
            }
        });
}

// KUPON KODU KOPYALAMA
function copyCouponCode(code) {
    if (navigator.clipboard) {
        navigator.clipboard.writeText(code);
    }
    showStoreToast('Kupon Kodu Kopyalandı!', `'${code}' kodunu sepet sayfasında kullanabilirsiniz.`, 'primary');
}

// ÜST MENÜ CANLI AJAX ARAMA ÖNERİLERİ VE SIGNALR MAĞAZA DUYURULARI
document.addEventListener('DOMContentLoaded', function () {
    refreshNavCounters();

    const searchInput = document.getElementById('globalSearchInput');
    const dropdown = document.getElementById('quickSearchDropdown');
    let searchTimer = null;

    if (searchInput && dropdown) {
        searchInput.addEventListener('input', function () {
            clearTimeout(searchTimer);
            const term = this.value.trim();
            if (term.length < 2) {
                dropdown.classList.add('d-none');
                dropdown.innerHTML = '';
                return;
            }

            searchTimer = setTimeout(() => {
                fetch('/Product/QuickSearch?term=' + encodeURIComponent(term))
                    .then(r => r.json())
                    .then(items => {
                        if (!items || items.length === 0) {
                            dropdown.innerHTML = '<div class="p-3 text-muted small text-center">Eşleşen ürün bulunamadı.</div>';
                            dropdown.classList.remove('d-none');
                            return;
                        }

                        dropdown.innerHTML = items.map(p => `
                            <a href="/Product/Details/${p.id}" class="d-flex align-items-center gap-3 p-2 px-3 text-decoration-none text-dark border-bottom">
                                <img src="${p.imageUrl}" alt="${p.name}" class="rounded" style="width:44px;height:34px;object-fit:cover;">
                                <div class="flex-grow-1 overflow-hidden">
                                    <div class="fw-semibold small text-truncate">${p.name}</div>
                                    <div class="text-muted" style="font-size:0.74rem;">${p.category}</div>
                                </div>
                                <span class="fw-bold text-success small">${p.price}</span>
                            </a>`).join('');
                        dropdown.classList.remove('d-none');
                    });
            }, 220);
        });

        document.addEventListener('click', function (e) {
            if (!searchInput.contains(e.target) && !dropdown.contains(e.target)) {
                dropdown.classList.add('d-none');
            }
        });
    }

    // SignalR Mağaza İstemcisi (Yöneticiden gelen canlı kampanya duyuruları ve canlı sipariş durumu için)
    if (typeof signalR !== 'undefined') {
        window.storeHubConnection = new signalR.HubConnectionBuilder()
            .withUrl('/orderHub')
            .withAutomaticReconnect()
            .build();

        window.storeHubConnection.on('ReceiveStoreAnnouncement', function (ann) {
            showStoreToast(`📢 ${ann.title}`, ann.message, 'primary');
        });

        window.storeHubConnection.on('ReceiveOrderStatusChanged', function (payload) {
            // Eğer müşteri ilgili sipariş sayfasındaysa durumu F5 atmadan canlı güncelle
            const statusBadge = document.getElementById('live-order-status-' + payload.orderId);
            if (statusBadge) {
                statusBadge.textContent = payload.newStatus;
                statusBadge.className = 'badge fs-6 bg-primary';
                showStoreToast('Sipariş Durumunuz Güncellendi!', `#${payload.orderNumber} yeni durum: ${payload.newStatus}`, 'info');
            }
            if (typeof window.updateOrderTimelineLive === 'function') {
                window.updateOrderTimelineLive(payload.orderId, payload.newStatus);
            }
        });

        window.storeHubConnection.start().catch(() => {});
    }
});
