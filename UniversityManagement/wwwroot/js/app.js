(() => {
    const API_BASE_KEY = 'univerra_api_base';
    let apiBase = localStorage.getItem(API_BASE_KEY) || '';
    let students = [];
    let selectedId = null;

    const $ = (id) => document.getElementById(id);

    function init() {
        $('apiBase').value = apiBase;
        $('saveApi').addEventListener('click', () => {
            apiBase = $('apiBase').value.trim().replace(/\/$/, '');
            localStorage.setItem(API_BASE_KEY, apiBase);
            loadStudents();
        });
        $('applyFilter').addEventListener('click', loadStudents);
        $('resetFilter').addEventListener('click', () => {
            $('filterName').value = '';
            $('filterDept').value = '';
            loadStudents();
        });
        loadStudents();
    }

    async function loadStudents() {
        const name = $('filterName').value.trim();
        const dept = $('filterDept').value.trim();
        const params = new URLSearchParams();
        if (name) params.append('name', name);
        if (dept) params.append('departmentId', dept);

        setApiStatus('Loading…', '');
        const body = $('studentsBody');
        body.innerHTML = '<tr><td colspan="5" class="empty">Loading…</td></tr>';

        try {
            const url = `${apiBase || ''}/api/Students${params.toString() ? '?' + params : ''}`;
            const res = await fetch(url, { headers: { 'Accept': 'application/json' } });
            if (!res.ok) throw new Error(`HTTP ${res.status}`);
            students = await res.json();
            setApiStatus('OK', new Date().toLocaleTimeString());
            renderStudents();
            renderStats();
        } catch (err) {
            setApiStatus('Error', err.message);
            body.innerHTML = `<tr><td colspan="5" class="empty">Failed to load. Check API base URL.</td></tr>`;
        }
    }

    function setApiStatus(text, time) {
        $('statApi').textContent = text;
        $('statApiTime').textContent = time || '—';
    }

    function renderStats() {
        $('statTotal').textContent = students.length;
        const depts = new Set(students.map(s => s.departmentId).filter(x => x != null));
        $('statDepts').textContent = depts.size;
        const nameF = $('filterName').value.trim();
        const deptF = $('filterDept').value.trim();
        $('statFilter').textContent = (nameF || deptF) ? [nameF, deptF && `Dept ${deptF}`].filter(Boolean).join(' · ') : 'All';
    }

    function initials(s) {
        return `${(s.firstName || '?')[0]}${(s.lastName || '')[0] || ''}`.toUpperCase();
    }

    function renderStudents() {
        const body = $('studentsBody');
        if (!students.length) {
            body.innerHTML = '<tr><td colspan="5" class="empty">No students found</td></tr>';
            return;
        }
        body.innerHTML = students.map(s => `
      <tr data-id="${s.studentId}" class="${s.studentId === selectedId ? 'selected' : ''}">
        <td><span class="student-id">#${s.studentId}</span></td>
        <td>
          <div class="student-cell">
            <div class="chip-avatar">${initials(s)}</div>
            <div>
              <div class="student-name">${escapeHtml(`${s.firstName || ''} ${s.lastName || ''}`.trim() || 'Unnamed')}</div>
              <div class="student-id">ID ${s.studentId}</div>
            </div>
          </div>
        </td>
        <td>${escapeHtml(s.email || '—')}</td>
        <td>${s.departmentId != null ? `<span class="dept-badge">Dept ${s.departmentId}</span>` : '<span class="student-id">—</span>'}</td>
        <td><button class="btn btn-ghost btn-sm" data-view="${s.studentId}">View</button></td>
      </tr>
    `).join('');

        body.querySelectorAll('tr').forEach(row => {
            row.addEventListener('click', () => selectStudent(Number(row.dataset.id)));
        });
    }

    async function selectStudent(id) {
        selectedId = id;
        renderStudents();
        const pane = $('detailPane');
        pane.innerHTML = '<div class="detail-empty">Loading…</div>';
        try {
            const url = `${apiBase || ''}/api/Students/${id}`;
            const res = await fetch(url, { headers: { 'Accept': 'application/json' } });
            if (!res.ok) throw new Error(`HTTP ${res.status}`);
            const s = await res.json();
            pane.innerHTML = `
        <div class="detail-header">
          <div class="detail-avatar">${initials(s)}</div>
          <div class="detail-name">${escapeHtml(`${s.firstName || ''} ${s.lastName || ''}`.trim() || 'Unnamed')}</div>
          <div class="detail-email">${escapeHtml(s.email || 'No email')}</div>
        </div>
        <div class="detail-fields">
          <div class="field"><div class="field-label">Student ID</div><div class="field-value">#${s.studentId}</div></div>
          <div class="field"><div class="field-label">First Name</div><div class="field-value">${escapeHtml(s.firstName || '—')}</div></div>
          <div class="field"><div class="field-label">Last Name</div><div class="field-value">${escapeHtml(s.lastName || '—')}</div></div>
          <div class="field"><div class="field-label">Email</div><div class="field-value">${escapeHtml(s.email || '—')}</div></div>
          <div class="field"><div class="field-label">Department</div><div class="field-value">${s.departmentId ?? '—'}</div></div>
        </div>
      `;
        } catch (err) {
            pane.innerHTML = `<div class="detail-empty">Failed to load student.<br/><small>${escapeHtml(err.message)}</small></div>`;
        }
    }

    function escapeHtml(str) {
        return String(str).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    }

    document.addEventListener('DOMContentLoaded', init);
})();
