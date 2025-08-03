async function loadTournaments() {
    try {
        const response = await fetch("https://localhost:7223/api/Tournament");
        if (!response.ok) throw new Error("API çağırışı uğursuz oldu");
        const result = await response.json();
        const tournaments = result;

        console.log(tournaments)
        const grid = document.getElementById('tournamentGrid');

        function getDifficultyInfo(d) {
            return {
                1: {
                    text: 'EASY',
                    className: 'easy',


                },
                2: {
                    text: 'HARD',
                    className: 'hard',

                },
                3: {
                    text: 'EXTREME',
                    className: 'extreme',
                    icon: 'images/skeleton.gif'
                }
            }[d] || {
                text: 'UNKNOWN',
                className: '',
                icon: ''
            };
        }



        tournaments.forEach(t => {
            const diff = getDifficultyInfo(t.difficulty);

            const card = document.createElement('div');
            card.className = `tournament-card ${diff.className}`;
            card.id = t.id;

            card.innerHTML = `
      <div>
        <div class="icon" style="background-image: url('${diff.icon}')"></div>
        <h3>${t.name.toUpperCase()}</h3>
        <div class="difficulty ${diff.className}">${diff.text}</div>
        <div class="start-date">Start: ${t.startDate.split('T')[0]}</div>
        <div class="reward">Reward: ${t.reward ?? 'None'}</div>
        <button class="join-button">JOIN NOW</button>
      </div>
    `;

            grid.appendChild(card);
        });

    } catch (error) {
        console.error("Xəta baş verdi:", error);
    }
}

window.addEventListener("DOMContentLoaded", loadTournaments);


let selectedPokemonId = null;
let currentTournamentId = null;
let trainerId = localStorage.getItem("trainerId")
async function loadPokemons() {
    const container = document.getElementById('pokemonList');
    container.innerHTML = "Loading...";
    try {
        const response = await fetch(`https://localhost:7223/api/Pokemon?trainerId=${trainerId}`);
        if (!response.ok) throw new Error("Pokémonları yükləmək mümkün olmadı");

        const result = await response.json();
        const pokemons = result

        container.innerHTML = '';

        pokemons.forEach(p => {
            const div = document.createElement('div');
            div.className = 'pokemon-card';
            div.dataset.id = p.id;

            div.innerHTML = `
            <h3>${p.name}</h3>
            <p>HP: ${p.hp}</p>
            <p>Attack: ${p.attack}</p>
        `;

            div.addEventListener('click', () => {
                document.querySelectorAll('.pokemon-card').forEach(c => c.classList.remove('selected'));
                div.classList.add('selected');
                selectedPokemonId = p.id;
                document.getElementById('confirmSelection').disabled = false;
            });

            container.appendChild(div);
        });

        if (pokemons.length === 0) {
            container.innerHTML = 'No Pokémon available.';
        }
    } catch (err) {
        container.innerHTML = 'Xəta baş verdi: ' + err.message;
    }
}

function closeModal() {
    document.getElementById('pokemonModal').style.display = 'none';
    selectedPokemonId = null;
    currentTournamentId = null;
    document.getElementById('confirmSelection').disabled = true;
    document.getElementById('pokemonList').innerHTML = '';
}

document.getElementById('closeModal').addEventListener('click', closeModal);

window.addEventListener('click', function (e) {
    const modal = document.getElementById('pokemonModal');
    if (e.target === modal) {
        closeModal();
    }
});

document.getElementById('confirmSelection').addEventListener('click', () => {
    if (!selectedPokemonId || !currentTournamentId) return;


    localStorage.setItem("TournamentId", currentTournamentId)
    localStorage.setItem("PokemonId", selectedPokemonId)
    window.location.href = "Battle.html";

    closeModal();
});


document.addEventListener('click', async function (e) {
    if (e.target.matches('.join-button')) {
        const card = e.target.closest('.tournament-card');
        currentTournamentId = card?.id;
        if (!currentTournamentId) {
            console.error("Turnir ID-si tapılmadı!");
            return;
        }

        document.getElementById('pokemonModal').style.display = 'flex';

        await loadPokemons();
    }
});
