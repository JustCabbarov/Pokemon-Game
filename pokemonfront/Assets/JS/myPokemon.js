document.addEventListener("DOMContentLoaded", async () => {
    const trainerID = localStorage.getItem('trainerId');
    const pokemonListElement = document.getElementById("pokemonList");

    try {
        const response = await fetch(`https://localhost:7223/api/Pokemon?trainerId=${trainerID}`);

        if (!response.ok) throw new Error("Server error");

        const result = await response.json();
        console.log("Result:", result);

        const pokemons = result

        if (pokemons.length === 0) {
            pokemonListElement.innerHTML = "<p>You have no Pokémons yet!</p>";
            return;
        }

        pokemons.forEach(pokemon => {
            const card = document.createElement("div");
            card.classList.add("pokemon-card");
            card.setAttribute("data-id", pokemon.id);

         const baseUrl = "https://localhost:7223";
const imageUrl = pokemon.image
  ? (pokemon.image.startsWith('/uploads/')
      ? `${baseUrl}${pokemon.image}`
      : `${baseUrl}/uploads/${pokemon.image}`)
  : ""; 

            console.log('imageUrl:', imageUrl);

            card.innerHTML = `
  <div class="card" style="background-image: url('${imageUrl}');">
    <div class="stat-circle level">${pokemon.level}</div>
    <div class="stat-circle attack">${pokemon.attack}</div>
    <div class="stat-circle hp">${pokemon.hp}</div>

    <h3>${pokemon.name}</h3>

    <div class="info-box">
        <p><strong>Category:</strong> ${pokemon.category?.name ?? 'Unknown'}</p>
        <p><strong>Ability:</strong> ${pokemon.ability?.name ?? 'None'}</p>
    </div>
  </div>
`;



            // Click event əlavə olunur
            card.addEventListener("click", () => {
                const pokemonId = card.getAttribute("data-id");
                localStorage.setItem("PokemonId", pokemonId);

                openModalById(pokemonId); // MODAL BURADA AÇILMALIDIR
            });


            pokemonListElement.appendChild(card);
        });

    } catch (error) {
        console.error("Failed to load Pokémon data:", error);
        pokemonListElement.innerHTML = "<p>Failed to load Pokémon data.</p>";
    }
});



let initialStats = {};
let currentStats = {};
let statPoint = 0;
let selectedPokemonId = localStorage.getItem("PokemonId");


async function openModalById(selectedPokemonId) {
    try {
        const res = await fetch(`https://localhost:7223/api/Pokemon/GetPokemonInclides/${selectedPokemonId}`);
        if (!res.ok) throw new Error("Statlar tapılmadı");

        const stat = await res.json();

        statPoint = stat.statPoints || 0;
        openModal(stat);
    } catch (error) {
        console.error("Stat məlumatı yüklənmədi:", error);
        alert("Pokémon statları yüklənə bilmədi.");
    }
}

function openModal(pokemon) {
    selectedPokemonId = pokemon.id;

    if (!pokemon.currentStats) {
        alert("Stat məlumatı mövcud deyil.");
        return;
    }

    initialStats = {
        attack: pokemon.currentStats.attack,
        defense: pokemon.currentStats.defense,
        speed: pokemon.currentStats.speed
    };

    currentStats = { ...initialStats };

    document.getElementById("modalName").textContent = pokemon.name;
    updateModalUI();
    document.getElementById("statModal").style.display = "flex";
}


function closeModal() {
    document.getElementById("statModal").style.display = "none";
    selectedPokemonId = null;
}


function getUsedPoints() {
    return (currentStats.attack - initialStats.attack) +
        (currentStats.defense - initialStats.defense) +
        (currentStats.speed - initialStats.speed);
}


function getRemainingPoints() {
    return statPoint - getUsedPoints();
}

function updateModalUI() {
    document.getElementById("modalAttack").textContent = currentStats.attack;
    document.getElementById("modalDefense").textContent = currentStats.defense;
    document.getElementById("modalSpeed").textContent = currentStats.speed;
    document.getElementById("remainingPoints").textContent = getRemainingPoints();
}

function increase(stat) {
    if (getRemainingPoints() > 0) {
        currentStats[stat]++;
        updateModalUI();
    }
}


function decrease(stat) {
    if (currentStats[stat] > initialStats[stat]) {
        currentStats[stat]--;
        updateModalUI();
    }
}

async function sendStats() {
    try {
        const attackDiff = currentStats.attack - initialStats.attack;
        const defenseDiff = currentStats.defense - initialStats.defense;
        const speedDiff = currentStats.speed - initialStats.speed;

        const res = await fetch("https://localhost:7223/api/Pokemon/AssignStats", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                pokemonId: selectedPokemonId,
                attack: attackDiff,
                defense: defenseDiff,
                speed: speedDiff
            })
        });

        if (!res.ok) throw new Error("Server error");

        alert("Stats successfully updated!");
        closeModal();

    } catch (error) {
        console.error(error);
        alert("Failed to send stats");
    }
}

