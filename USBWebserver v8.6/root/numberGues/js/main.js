// In js/main.js
setInterval(function() {
  fetch('inc/timer.php?rand=' + Math.random())
    .then(response => response.json())
    .then(data => {
        // Update the timer div with passed time and time left
        document.getElementById("timer").textContent = 
          "Time Passed: " + data.passedTime + " sec, Time Left: " + data.timeLeft + " sec";
          
        // Optionally: If time is up, disable the guess form
        if (data.timeLeft <= 0) {
            // For example, disable the guess button:
            document.querySelector('button[name="game"]').disabled = true;
            document.getElementById("timer").textContent += " - Time is up!";
        }
    })
    .catch(error => console.error('Error fetching timer data:', error));
}, 1000);
