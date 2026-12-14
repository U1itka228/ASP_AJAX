(() => {
    const form = document.getElementById('resume-form');
    const status = document.getElementById('status');
    const result = document.getElementById('result');
    const list = document.getElementById('students-list');
    const button = form.querySelector('button[type="submit"]');
    const token = () => form.querySelector('input[name="__RequestVerificationToken"]').value;
    function message(text, error = false) {
        status.textContent = text;
        status.classList.toggle('is-error', error);
    }
    function node(tag, text, cls) {
        const el = document.createElement(tag);
        el.textContent = text;
        if (cls) el.className = cls;
        return el;
    }
    async function loadStudents() {
        try {
            const response = await fetch('?handler=Students');
            if (!response.ok) throw new Error();
            const students = await response.json();
            list.replaceChildren();
            if (!students.length) list.append(node('p', 'Пока нет резюме.'));
            for (const student of students) {
                const card = node('article', '', 'mini-card');
                card.append(node('h3', student.name), node('p', [student.desiredPosition || student.speciality, student.course, student.city, student.employmentType].filter(Boolean).join(' · ')));
                const actions = node('div', '', 'form-actions');
                const link = node('a', 'Подробнее', 'resume-back-link');
                link.href = '/Resume/' + encodeURIComponent(student.id);
                actions.append(link);
                if (student.canDelete) {
                    const del = node('button', 'Удалить', 'my-resume-delete');
                    del.type = 'button';
                    del.addEventListener('click', async () => {
                        if (!confirm('Удалить резюме?')) return;
                        del.disabled = true;
                        try {
                            const response = await fetch('?handler=Delete&id=' + encodeURIComponent(student.id), {method: 'POST', headers: {'RequestVerificationToken': token()}});
                            if (!response.ok || !(await response.json()).success) throw new Error();
                            result.hidden = true;
                            message('Резюме удалено.');
                            await loadStudents();
                        } catch { message('Не удалось удалить резюме.', true); del.disabled = false; }
                    });
                    actions.append(del);
                }
                card.append(actions);
                list.append(card);
            }
        } catch { list.replaceChildren(node('p', 'Не удалось загрузить список резюме.')); }
    }
    form.addEventListener('submit', async event => {
        event.preventDefault();
        button.disabled = true;
        button.textContent = 'Сохранение…';
        result.hidden = true;
        message('');
        try {
            const response = await fetch(window.location.pathname, {method: 'POST', body: new FormData(form)});
            const data = await response.json();
            if (!response.ok) throw new Error(data.errors?.join(' · ') || 'Ошибка сохранения');
            form.reset();
            document.getElementById('result-name').textContent = data.name;
            document.getElementById('result-details').textContent = [data.desiredPosition, data.city, data.employmentType].filter(Boolean).join(' · ');
            document.getElementById('result-experience').textContent = data.experience || '';
            document.getElementById('result-link').href = data.url;
            result.hidden = false;
            message('Резюме успешно сохранено в базе данных.');
            await loadStudents();
        } catch (error) { message(error.message || 'Не удалось сохранить резюме.', true); }
        finally { button.disabled = false; button.textContent = 'Опубликовать резюме'; }
    });
    form.addEventListener('reset', () => { result.hidden = true; message(''); });
    loadStudents();
})();
