const url = "http://localhost:5151/api/v1/persons";
const getAllPersonsURL = `${url}/`;
const postNewPersonsURL = `${url}/`;

const loadButton = document.getElementById('load');
loadButton.addEventListener('click', async () => {
    let response = await fetch(getAllPersonsURL);
    let persons = await response.json();
    const usersList = document.getElementById('persons');
    usersList.innerHTML = '';

    for (const person of persons) {
        usersList.innerHTML += `
                    <li>${person.lastName} ${person.firstName}</li>
                `;
    }
});

const form = document.getElementById('person-form');
form.addEventListener('submit', async (event) => {
    event.preventDefault();

    const id = document.getElementById('id').value;
    const firstName = document.getElementById('first-name').value;
    const lastName = document.getElementById('last-name').value;
    const dateOfBirth = document.getElementById('date-of-birth').value;

    let response = await fetch(postNewPersonsURL, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            id: id,
            firstName: firstName,
            lastName: lastName,
            dateOfBirth: dateOfBirth
        })
    });

    if (response.ok) {
        const usersList = document.getElementById('persons');
        let person = await response.json();
        usersList.innerHTML += `
                    <li>${person.lastName} ${person.firstName}</li>
                `;
    } else {
        alert(
            'Error: ' + response.status + ' ' + response.statusText
        );
    }
});
