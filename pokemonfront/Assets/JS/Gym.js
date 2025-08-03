document.addEventListener("DOMContentLoaded", async () => {
    const trainerId = parseInt(localStorage.getItem("trainerId"));
    const pokemonId = parseInt(localStorage.getItem("PokemonId"));

    if (!trainerId || !pokemonId) {
        alert("Trainer və ya Pokémon ID tapılmadı. Zəhmət olmasa daxil olun.");
        return;
    }

    const roomsList = document.getElementById("roomsList");
    const createRoomBtn = document.getElementById("createRoomBtn");
    const battleLogArea = document.getElementById("battleLog");

    if (!roomsList || !createRoomBtn || !battleLogArea) {
        console.error("Lazımi HTML elementlər tapılmadı.");
        return;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("https://localhost:7223/battlehub", {
            skipNegotiation: true,
            transport: signalR.HttpTransportType.WebSockets
        })
        .configureLogging(signalR.LogLevel.Information)
        .build();

   

    connection.on("ReceiveBattleLog", logLine => {
        appendLog(logLine);
    });

    connection.on("BattleEnded", result => {
        appendLog(`<strong>Döyüş bitdi! Qalib Trainer ID: ${result.winnerTrainerId}</strong>`, true);
    });

    connection.on("RoomListUpdated", () => {
        console.log("RoomListUpdated gəldi, otaqlar yenilənir...");
        loadRooms();
    });

    connection.onclose(err => {
        console.error("SignalR bağlantısı kəsildi:", err?.message || err);
        alert("Server bağlantısı kəsildi, səhifəni yeniləyin.");
    });

    try {
        await connection.start();
        console.log("SignalR qoşuldu");
        await loadRooms();
        createRoomBtn.disabled = false;
    } catch (err) {
        console.error("SignalR qoşulma xətası:", err);
        alert("SignalR qoşulması alınmadı.");
        return;
    }

    async function loadRooms() {
        try {
            console.log("Otaqlar yüklənir...");
            const rooms = await connection.invoke("GetAvailableRooms");
            console.log("Otaqlar alındı:", rooms);

            roomsList.innerHTML = "";
            if (!rooms.length) {
                roomsList.innerHTML = "<li>Boş otaq yoxdur</li>";
                return;
            }

            rooms.forEach(room => {
                const card = document.createElement("div");
                card.className = "room-card";

                const title = document.createElement("h3");
                title.textContent = `Room ID: ${room.roomId}`;

                const hostInfo = document.createElement("p");
                hostInfo.textContent = `Host Trainer ID: ${room.hostTrainerId}`;

                const joinBtn = document.createElement("button");
                joinBtn.textContent = "Qoşul";
                joinBtn.className = "join-button";

                joinBtn.addEventListener("click", async () => {
                    try {
                        await connection.invoke("JoinRoom", room.roomId, trainerId, pokemonId);
                        localStorage.setItem("RoomId", room.roomId);
                        console.log("Otağa qoşuldun! Döyüş başlayacaq.");

                        // 300ms gecikmə, redirect-dən əvvəl event getsin
                        setTimeout(() => {
                            window.location.href = `GymBattle.html?roomId=${room.roomId}`;
                        }, 300);
                    } catch (e) {
                        alert("Otağa qoşulmaq alınmadı: " + e.message);
                    }
                });

                card.append(title, hostInfo, joinBtn);
                roomsList.appendChild(card);
            });
        } catch (e) {
            console.error("Otaqlar yüklənmədi:", e);
            roomsList.innerHTML = "<li>Otaqlar yüklənərkən xəta baş verdi</li>";
        }
    }

    createRoomBtn.addEventListener("click", async () => {
        try {
            const roomId = await connection.invoke("CreateRoom", trainerId, pokemonId);
            await connection.invoke("JoinRoom", roomId, trainerId, pokemonId);

            localStorage.setItem("RoomId", roomId);
            console.log("Otaq yaradıldı və qoşuldun: " + roomId);

            setTimeout(() => {
                window.location.href = `GymBattle.html?roomId=${roomId}`;
            }, 300);
        } catch (e) {
            alert("Otaq yaratmaq və qoşulmaq alınmadı: " + e.message);
        }
    });

    function appendLog(message, isHTML = false) {
        const p = document.createElement("p");
        if (isHTML) p.innerHTML = message;
        else p.innerText = message;
        battleLogArea.appendChild(p);
        battleLogArea.scrollTop = battleLogArea.scrollHeight;
    }
});
