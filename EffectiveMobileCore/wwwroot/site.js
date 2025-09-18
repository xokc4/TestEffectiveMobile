document.addEventListener('DOMContentLoaded', () => {
    const apiBase = '/api/platforms';

    async function fetchPlatforms(query = null) {
        const url = query ? `${apiBase}?query=${encodeURIComponent(query)}` : apiBase;
        const res = await fetch(url);
        const data = await res.json();
        renderPlatforms(data);
    }

    function renderPlatforms(platforms) {
        const list = document.getElementById('resultList');
        list.innerHTML = '';
        if (!platforms || platforms.length === 0) {
            list.innerHTML = '<li>Нет результатов</li>';
            return;
        }

        platforms.forEach(p => {
            // безопасный доступ и fallback
            const name = p.Name || p.name || 'Unknown';
            const locations = p.Locations || p.locations || [];
            const li = document.createElement('li');
            li.textContent = `${name} — ${locations.join(', ')}`;
            list.appendChild(li);
        });
    }


    document.getElementById('searchBtn').onclick = () => {
        fetchPlatforms(document.getElementById('query').value.trim());
    };

    document.getElementById('showAllBtn').onclick = () => {
        document.getElementById('query').value = '';
        fetchPlatforms();
    };

    document.getElementById('uploadBtn').onclick = async () => {
        const fileInput = document.getElementById('fileInput');
        if (!fileInput.files.length) return alert('Выберите файл!');
        const formData = new FormData();
        formData.append('file', fileInput.files[0]);
        const res = await fetch(`${apiBase}/upload`, { method: 'POST', body: formData });
        if (res.ok) { alert('Файл загружен:'); fetchPlatforms(); }
        else { alert('Ошибка: ' + await res.text()); }
    };

    fetchPlatforms(); 
});
