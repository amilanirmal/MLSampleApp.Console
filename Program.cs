using MLSampleApp_Console;

PredectiveModel.ModelInput modelInput = new()
{
    UDI = 2F,
    Product_ID = @"L47181",
    Air_temperature = 298.2F,
    Process_temperature = 308.7F,
    Rotational_speed = 1408F,
    Torque = 46.3F,
    Tool_wear = 3F
};
Console.WriteLine("Comparing actual Machine_failure with predicted");
var scoreWithLabel = PredectiveModel.PredictAllLabels(modelInput);
Console.WriteLine($"{"Class",-40}{"Score",-20}");
Console.WriteLine($"{"-----",-40}{"-----",-20}");
foreach( var score in scoreWithLabel )
{
    Console.WriteLine($"{score.Key,-40}{score.Value,-20}");
}
var modelOutput = PredectiveModel.Predict(modelInput);
Console.WriteLine($"Single Prediction Result");
Console.WriteLine($"UDI: {modelInput.UDI}");
Console.WriteLine($"Product_ID: {modelInput.Product_ID}");
Console.WriteLine($"Air_temperature: {modelInput.Air_temperature}");
Console.WriteLine($"Air_temperature: {modelInput.Process_temperature}");
Console.WriteLine($"Air_temperature: {modelInput.Rotational_speed}");
Console.WriteLine($"Air_temperature: {modelInput.Torque}");
Console.WriteLine($"Air_temperature: {modelInput.Tool_wear}");
Console.WriteLine($"Machine_failure: {0F}");
Console.WriteLine($"=================== End of process , hit any key to finish " +
    $"=================================");
Console.ReadKey();