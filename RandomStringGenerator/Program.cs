using RandomStringGenerator;

const int length = 10;
const bool lower = true;
const bool upper = true;
const bool number = true;
const bool symbol = true;

var properties = new GenerationProperties(length, lower, upper, number, symbol);
var generator = new RandomString();
var randomString = generator.Generate(properties);

Console.WriteLine(randomString);