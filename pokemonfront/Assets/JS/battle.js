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
  await wait(2000);

  for (const line of battleLog) {
    const match = line.match(/(\w+) attacks! (\w+) HP: (\d+)/);
    if (match) {
      const attacker = match[1];
      const defender = match[2];
      const newHP = parseInt(match[3]);

      updateHP(defender, newHP);
      await animateAttack(attacker, defender);
      await wait(2000);
    }
  }
}

async function animateAttack(attackerName, defenderName) {
  // CSS seçiciləri düzəldildi (# ilə id seçimi)
  const attackerEls = document.querySelectorAll(
    `#player-card[data-pokemon-name="${attackerName}"] .card, #enemy-card[data-pokemon-name="${attackerName}"] .card`
  );
  const defenderEls = document.querySelectorAll(
    `#player-card[data-pokemon-name="${defenderName}"] .card, #enemy-card[data-pokemon-name="${defenderName}"] .card`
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

// Stil əlavə edilir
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

document.addEventListener("DOMContentLoaded", async () => {
  const pokemonListElement = document.getElementById("pokemonList");

  const PokemonId = localStorage.getItem("PokemonId");
  if (!PokemonId) {
    pokemonListElement.innerHTML = "<p>Seçilmiş Pokémon yoxdur.</p>";
    return;
  }

  try {
    const response = await fetch(
      `https://localhost:7223/api/Pokemon/GetPokemonInclides/${PokemonId}`
    );
    if (!response.ok) throw new Error("Server error");

    const result = await response.json();
    console.log("Result:", result);

    if (!result || Object.keys(result).length === 0) {
      pokemonListElement.innerHTML = "<p>You have no Pokémons yet!</p>";
      return;
    }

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

    pokemonListElement.appendChild(card);
  } catch (error) {
    console.error("Fetch error:", error);
    pokemonListElement.innerHTML = "<p>Error loading Pokémon data.</p>";
  }

  // Start battle düyməsini tapıb görünür edirik və event bağlayırıq
  const startBtn = document.getElementById("startBattleBtn");
  if (startBtn) {
    startBtn.style.display = "inline-block";
    startBtn.addEventListener("click", startBattle);
  }
});

async function startBattle() {
  console.log("startBattle çağrıldı");

  const tournamentId = localStorage.getItem("TournamentId");
  const userId = localStorage.getItem("trainerId");
  const userPokemonId = localStorage.getItem("PokemonId");

  console.log("TournamentId:", tournamentId, "userId:", userId, "userPokemonId:", userPokemonId);

  if (!tournamentId || !userId || !userPokemonId) {
    console.warn("Lazımi məlumatlar localStorage-da yoxdur.");
    return;
  }

  let enemyId;
  let battleLog = [];
  let battleResult;

  try {
    const response = await fetch("https://localhost:7223/api/Tournament/StartBattle", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        tournamentId: Number(tournamentId),
        userId: Number(userId),
        userPokemonId: Number(userPokemonId),
      }),
    });

    if (!response.ok) throw new Error("Server error");

    const result = await response.json();
    console.log("StartBattle response:", result);

    battleResult = result.isVictory;
    enemyId = result.wildPokemonId;
    battleLog = Array.isArray(result.battleLog) ? result.battleLog : result.battleLog?.$values || [];

    console.log("BattleLog length:", battleLog.length);
    console.log("BattleLog content:", battleLog);

  } catch (err) {
    console.error("StartBattle xətası:", err.message);
    return;
  }

  // ❗ DAXİLİ ELEMENTLƏR BURDA TAPILMALIDIR
  const pokemonListElement = document.getElementById("pokemonList");

  try {
    const response = await fetch(`https://localhost:7223/api/Pokemon/GetPokemonInclides/${enemyId}`);
    if (!response.ok) throw new Error("Server error");

    const result = await response.json();
    console.log("Wild Pokémon Result:", result);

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

    pokemonListElement.appendChild(enemyCard);
  } catch (error) {
    console.error("Wild Pokémon yüklənmədi:", error);
  }

  // 🟡 Döyüş animasiyası
  await applyBattleLog(battleLog);

  // 🟢 Qələbə mesajı
  const victoryMessage = document.getElementById("winOverlay");
  if (battleResult === true) {
    victoryMessage.classList.add("show");
    await wait(3000);
    victoryMessage.classList.remove("show");
    window.location.href = "/Tournament.html";
  } else {
    victoryMessage.classList.remove("show");
  }
}
