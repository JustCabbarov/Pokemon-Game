function updateHP(pokemonName, newHP) {
    const hpElement = document.getElementById(`hpValue${pokemonName}`);
    if (hpElement) {
        hpElement.textContent = newHP;
    }
}

function wait(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

async function applyBattleLog(battleLog) {
    if (!battleLog || battleLog.length === 0) {
        await wait(1000);
        return;
    }

    await wait(1000);
    for (const line of battleLog) {
        if (!line.includes("attacks!")) {

            continue;
        }

        const match = line.match(/(\w+)\s*attacks!\s*(\w+)\s*HP:\s*(\d+)/i);
        if (match) {
            const attacker = match[1];
            const defender = match[2];
            const newHP = parseInt(match[3]);

            updateHP(defender, newHP);
            await animateAttack(attacker, defender);
            await wait(1500);
        }
    }
}



async function animateAttack(attackerName, defenderName) {
    const attackerEls = document.querySelectorAll(
        `[id="player-card"][data-pokemon-name="${attackerName}"] .card, [id="enemy-card"][data-pokemon-name="${attackerName}"] .card`
    );
    const defenderEls = document.querySelectorAll(
        `[id="player-card"][data-pokemon-name="${defenderName}"] .card, [id="enemy-card"][data-pokemon-name="${defenderName}"] .card`
    );

    if (attackerEls.length === 0 || defenderEls.length === 0) {
        console.warn("Kart tapılmadı:", attackerName, defenderName);
        return;
    }

    attackerEls.forEach(el => el.classList.add("shake"));
    defenderEls.forEach(el => el.classList.add("hit"));

    await wait(500);

    attackerEls.forEach(el => el.classList.remove("shake"));
    defenderEls.forEach(el => el.classList.remove("hit"));
}


const style = document.createElement("style");
style.innerHTML = `
  .shake {
    animation: shake 0.5s;
  }
  @keyframes shake {
    0% { transform: translate(1px, 0); }
    25% { transform: translate(-2px, 0); }
    50% { transform: translate(2px, 0); }
    75% { transform: translate(-1px, 0); }
    100% { transform: translate(0, 0); }
  }
  .hit {
    background-color: #f88;
    transition: background-color 0.3s ease;
  }
`;
document.head.appendChild(style);




let selectedPokemonId = null;
const trainerId = localStorage.getItem("trainerId");


async function loadPokemons() {
    const container = document.getElementById('modalPokemonList');
    container.innerHTML = "Yüklənir...";

    try {
        const response = await fetch(`https://localhost:7223/api/Pokemon?trainerId=${trainerId}`);
        if (!response.ok) throw new Error("Yükləmə xətası");

        const result = await response.json();
        const pokemons = result

        container.innerHTML = '';

        if (pokemons.length === 0) {
            container.innerHTML = 'Heç bir Pokémon tapılmadı.';
            return;
        }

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

    } catch (err) {
        container.innerHTML = 'Xəta baş verdi: ' + err.message;
    }
}


document.getElementById('selectPokemonBtn').addEventListener('click', async () => {
    document.getElementById('pokemonModal').style.display = 'flex';
    await loadPokemons();
});


document.getElementById('closeModal').addEventListener('click', () => {
    document.getElementById('pokemonModal').style.display = 'none';
    selectedPokemonId = null;
    document.getElementById('confirmSelection').disabled = true;
    document.getElementById('modalPokemonList').innerHTML = '';


    document.getElementById('startBattleBtn').style.display = 'none';
});


document.getElementById('confirmSelection').addEventListener('click', () => {
    if (!selectedPokemonId) return;

    localStorage.setItem("PokemonId", selectedPokemonId);
    document.getElementById('pokemonModal').style.display = 'none';


    document.getElementById('startBattleBtn').style.display = 'inline-block';
});


document.addEventListener("DOMContentLoaded", () => {
    document.getElementById('startBattleBtn').style.display = 'none';
});

document.getElementById('confirmSelection').addEventListener('click', async () => {
    if (!selectedPokemonId) return;

    localStorage.setItem("PokemonId", selectedPokemonId);
    document.getElementById('pokemonModal').style.display = 'none';
    document.getElementById('startBattleBtn').style.display = 'inline-block';

    const pokemonListElement = document.getElementById("pokemonList");
    pokemonListElement.innerHTML = "Yüklənir...";

    try {
        const response = await fetch(`https://localhost:7223/api/Pokemon/GetPokemonInclides/${selectedPokemonId}`);
        if (!response.ok) throw new Error("Server error");

        const result = await response.json();

        const { name, attack, hp, level, category, ability, image } = result;

        const baseUrl = "https://localhost:7223";
        const imageUrl =
            image && image.startsWith("/uploads/")
                ? `${baseUrl}${image}`
                : image
                    ? `${baseUrl}/uploads/${image}`
                    : "";

        const card = document.createElement("div");
        card.classList.add("pokemon-card");
        card.id = "player-card";
        card.setAttribute("data-pokemon-name", name);

        card.innerHTML = `
            <div class="card" style="background-image: url('${imageUrl}');">
                <div class="stat-circle level">${level}</div>
                <div class="stat-circle attack">${attack}</div>
                <div class="stat-circle hp" id="hpValue${name}">${hp}</div>
                <h3>${name}</h3>
                <div class="info-box">
                    <p><strong>Category:</strong> ${category?.name ?? "Unknown"}</p>
                    <p><strong>Ability:</strong> ${ability?.name ?? "None"}</p>
                </div>
            </div>
        `;

        // Əvvəlki varsa təmizlə
        pokemonListElement.innerHTML = "";
        pokemonListElement.appendChild(card);

    } catch (error) {
        console.error("Fetch error:", error);
        pokemonListElement.innerHTML = "<p>Pokémon məlumatları yüklənərkən xəta baş verdi.</p>";
    }
});


async function catchWildPokemon() {
    const pokemonId = localStorage.getItem("PokemonId");
    const trainerId = localStorage.getItem("trainerId");

    if (!pokemonId || !trainerId) {
        console.warn("PokemonId və ya trainerId localStorage-da yoxdur.");
        return;
    }

    try {
        const response = await fetch("https://localhost:7223/api/Battle/CatchWildPokemon", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                pokemonId: Number(pokemonId),
                trainerId: Number(trainerId),
            }),
        });

        if (!response.ok) throw new Error("Server error");

        const result = await response.json();
        console.log("CatchWildPokemon cavabı:", result);

        const wildPokemonId = result.message?.wildPokemonId;
        const battleLog = Array.isArray(result.message?.battleLog)
            ? result.message.battleLog
            : result.message?.battleLog?.$values || [];

        const isVictory = result.message?.isVictory;

        if (!wildPokemonId) {
            console.warn("Gələn cavabda wildPokemonId tapılmadı.");
            return;
        }

        await renderWildPokemonCard(wildPokemonId);


        await applyBattleLog(battleLog);


        const victoryMessage = document.getElementById("winOverlay");
        if (isVictory === true) {
            victoryMessage.classList.add("show");
            await wait(3000); // istifadəçiyə göstərmək üçün vaxt
            victoryMessage.classList.remove("show");

            await wait(1000); // əlavə gecikmə
            window.location.href = "/index.html";
        } else {
            victoryMessage.classList.remove("show");
        }

    } catch (error) {
        console.error("CatchWildPokemon xətası:", error);
    }
}


async function renderWildPokemonCard(pokemonId) {
    try {
        const response = await fetch(`https://localhost:7223/api/Pokemon/GetPokemonInclides/${pokemonId}`);
        if (!response.ok) throw new Error("Vəhşi Pokémon yüklənmədi.");

        const result = await response.json();
        console.log("Wild Pokémon Məlumatı:", result);

        if (!result || Object.keys(result).length === 0) {
            document.getElementById("enemy-card")?.remove();
            return;
        }

        const { name, attack, hp, level, category, ability, image } = result;

        document.getElementById("enemy-card")?.remove();

        const baseUrl = "https://localhost:7223";
        const imageUrl =
            image && image.startsWith("/uploads/")
                ? `${baseUrl}${image}`
                : image
                    ? `${baseUrl}/uploads/${image}`
                    : "";

        const enemyCard = document.createElement("div");
        enemyCard.classList.add("pokemon-card");
        enemyCard.id = "enemy-card";
        enemyCard.setAttribute("data-pokemon-name", name);

        enemyCard.innerHTML = `
      <div class="card" style="background-image: url('${imageUrl}');">
        <div class="stat-circle level">${level}</div>
        <div class="stat-circle attack">${attack}</div>
        <div class="stat-circle hp" id="hpValue${name}">${hp}</div>

        <h3>${name}</h3>

        <div class="info-box">
          <p><strong>Category:</strong> ${category?.name ?? "Unknown"}</p>
          <p><strong>Ability:</strong> ${ability?.name ?? "None"}</p>
        </div>
      </div>
    `;

        document.getElementById("pokemonList").appendChild(enemyCard);
    } catch (error) {
        console.error("Wild Pokémon render xətası:", error);
    }
}
document.getElementById("startBattleBtn").addEventListener("click", () => {
    catchWildPokemon();
});
