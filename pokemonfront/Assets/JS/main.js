





function unlockInteraction() {
    const blocker = document.getElementById('blocker-overlay');
    blocker.style.display = 'none';
}



function unlockInteraction() {
    const blocker = document.getElementById('blocker-overlay');
    blocker.style.display = 'none';
}






document.addEventListener('DOMContentLoaded', function () {
    const stop = localStorage.getItem('StopUsking');

    if (stop === '1') {
        // Kartları sil
        document.querySelectorAll('.pokemon-card').forEach(card => card.remove());

        // Xəbərdarlıq mesajı ver
        const content = document.querySelector('.content');
        content.innerHTML = `<h2>You have already selected your starter Pokémon!</h2>`;
        unlockInteraction()
        return;
    }

    // Əgər seçim edilməyibsə, seçim funksionallığını aktiv et
    const buttons = document.querySelectorAll('.select-btn');

    buttons.forEach(button => {
        button.addEventListener('click', async () => {
            const card = button.closest('.pokemon-card');
            const pokemonId = parseInt(card.getAttribute('data-id'));
            let data;
            if (pokemonId === 1) {
                data = {
                    name: "Pikachu",
                    description: "A quick and clever Pokémon that paralyzes enemies with a surge of electric energy.",
                    isWild: false,
                    isLegendary: false,
                    categoryId: 4,
                    abilityId: 5,
                    image: "" // boş string, çünki şəkil göndərilmir
                };
            } else if (pokemonId === 2) {
                data = {
                    name: "Charmander",
                    description: "A fiery spirit whose flames grow stronger the more it's pushed to the edge.",
                    isWild: false,
                    isLegendary: false,
                    categoryId: 5,
                    abilityId: 3,
                    image: "" // əlavə et
                };
            } else {
                data = {
                    name: "Squirtle",
                    description: "A calm defender who unleashes powerful water blasts when under pressure",
                    isWild: false,
                    isLegendary: false,
                    categoryId: 6,
                    abilityId: 4,
                    image: "" // əlavə et
                };
            }
            const formData = new FormData();
            formData.append("name", data.name);
            formData.append("description", data.description);
            formData.append("isWild", data.isWild);
            formData.append("isLegendary", data.isLegendary);
            formData.append("categoryId", data.categoryId);
            formData.append("abilityId", data.abilityId);
            formData.append("image", new File([], ""));



            try {
                const response = await fetch('https://localhost:7223/api/Pokemon', {
                    method: 'POST',
                    body: formData
                });



                if (!response.ok) {
                    throw new Error(`Server error: ${response.status}`);
                }

                const result = await response.json();
                console.log('Backend cavabı:', result);

                alert("Kart seçildi və göndərildi!");

                const trainerID = localStorage.getItem('trainerId');
                const pokemonID = result.id;

                const data2 = {
                    trainerId: trainerID,
                    pokemonId: pokemonID
                };

                try {
                    const linkResponse = await fetch('https://localhost:7223/api/Pokemon/AssignPokemonToTrainer', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json'
                        },
                        body: JSON.stringify(data2)
                    });

                    if (!linkResponse.ok) {
                        throw new Error(`TrainerPokemons'a əlavə edilə bilmədi: ${linkResponse.status}`);
                    }

                    // ✔ Artıq seçim edilib deyə yadda saxla
                    localStorage.setItem('StopUsking', '1');

                    // Kartları sil və mesaj ver
                    document.querySelectorAll('.pokemon-card').forEach(card => card.remove());

                    const content = document.querySelector('.content');
                    content.innerHTML = `<h2>You selected ${data.name} as your starter Pokémon!</h2>`;

                    unlockInteraction(); // Əgər overlay varsa

                } catch (error) {
                    console.error('Trainer ilə bağlama zamanı xəta:', error);
                    alert("Trainer ilə Pokémon bağlantısı qurulmadı.");
                }

            } catch (error) {
                console.error('Xəta baş verdi:', error);
                alert("Göndərmə zamanı xəta oldu.");
            }
        });
    });
});
