document.addEventListener("DOMContentLoaded", function () {
    const occupation = document.getElementById("occupation");
    if (!occupation) return;

    occupation.addEventListener("change", calculatePremium);

    const inputs = ["name", "ageNextBirthday", "dateOfBirth", "deathSumInsured"];
    inputs.forEach(id => {
        document.getElementById(id).addEventListener("input", function () {
            if (occupation.value) {
                calculatePremium();
            }
        });
    });
});

async function calculatePremium() {
    const message = document.getElementById("message");
    const resultCard = document.getElementById("resultCard");
    const monthlyPremium = document.getElementById("monthlyPremium");
    const ratingDetails = document.getElementById("ratingDetails");

    message.textContent = "";
    resultCard.classList.add("hidden");

    const request = {
        name: document.getElementById("name").value.trim(),
        ageNextBirthday: parseInt(document.getElementById("ageNextBirthday").value),
        dateOfBirth: document.getElementById("dateOfBirth").value.trim(),
        occupation: document.getElementById("occupation").value,
        deathSumInsured: parseFloat(document.getElementById("deathSumInsured").value)
    };

    if (!request.name || !request.ageNextBirthday || !request.dateOfBirth || !request.occupation || !request.deathSumInsured) {
        message.textContent = "Please fill all mandatory fields.";
        return;
    }

    try {
        const response = await fetch("/api/premium/calculate", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(request)
        });

        const data = await response.json();

        if (!response.ok) {
            message.textContent = data.message || "Validation failed. Please check input values.";
            return;
        }

        monthlyPremium.textContent = "$" + data.monthlyPremium.toFixed(2);
        ratingDetails.textContent = `Occupation: ${data.occupation}, Rating: ${data.rating}, Factor: ${data.ratingFactor}`;
        resultCard.classList.remove("hidden");
    } catch (error) {
        message.textContent = "Something went wrong while calculating premium.";
    }
}
