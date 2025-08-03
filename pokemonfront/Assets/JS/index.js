const existingTrainerId = localStorage.getItem('trainerId');
if (existingTrainerId) {
    window.location.href = 'main.html';
}
const form = document.getElementById('trainerForm');
const messageBox = document.getElementById('message');

form.addEventListener('submit', async function (e) {
    e.preventDefault();

    const name = form.elements['name'].value;
    const surname = form.elements['surname'].value;

    const data = {
        name: name,
        surname: surname,
        isNpc: false
    };

    try {
        const response = await fetch('https://localhost:7223/api/Trainer', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(data)
        });
        if (response.ok) {
            const responseData = await response.json();
            messageBox.textContent = 'Trainer successfully registered!';
            messageBox.style.color = 'green';
            form.reset();

            // localStorage-a qeyd et
            localStorage.setItem('trainerId', responseData.id);
            localStorage.setItem('trainerName', responseData.name);

            // Ana səhifəyə yönləndir
            window.location.href = 'main.html';
        } else {
            const error = await response.text();
            messageBox.textContent = 'Error: ' + error;
            messageBox.style.color = 'red';
        }

    } catch (err) {
        messageBox.textContent = 'Network error or API not reachable';
        messageBox.style.color = 'red';
    }
});