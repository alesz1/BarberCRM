// Sidebar toggle for mobile
document.addEventListener('DOMContentLoaded', function () {
    const toggle = document.querySelector('.sidebar-toggle');
    const sidebar = document.querySelector('.sidebar');

    if (toggle && sidebar) {
        toggle.addEventListener('click', function () {
            sidebar.classList.toggle('show');
        });

        // Close sidebar when clicking outside on mobile
        document.addEventListener('click', function (e) {
            if (window.innerWidth <= 768 &&
                !sidebar.contains(e.target) &&
                !toggle.contains(e.target)) {
                sidebar.classList.remove('show');
            }
        });
    }

    // Auto-fill valor based on servico selection
    const servicoSelect = document.getElementById('ServicoId');
    const valorInput = document.getElementById('ValorPago');
    if (servicoSelect && valorInput) {
        servicoSelect.addEventListener('change', function () {
            const option = this.options[this.selectedIndex];
            if (option && option.dataset.preco) {
                valorInput.value = option.dataset.preco;
            }
        });
    }
});
