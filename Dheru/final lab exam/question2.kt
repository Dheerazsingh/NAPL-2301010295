
fun String.countVowels(): Int {
    return count { it in "aeiouAEIOU" }
}

fun Int.isEven(): Boolean {
    return this % 2 == 0
}

fun main() {
    println("Vowels: " + "Hello".countVowels())

    println("10 is even: " + 10.isEven())

    var name: String? = null

    println("Length: " + (name?.length ?: 0))

    name = "Kotlin"
    println("Length: " + (name?.length ?: 0))
}
