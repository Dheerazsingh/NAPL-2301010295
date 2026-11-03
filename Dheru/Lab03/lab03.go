package main

import "fmt"

func square(ch chan string) {
	fmt.Println("Square goroutine started")
	result := 5 * 5
	ch <- fmt.Sprintf("Square: %d", result)
	fmt.Println("Square goroutine completed")
}

func cube(ch chan string) {
	fmt.Println("Cube goroutine started")
	result := 3 * 3 * 3
	ch <- fmt.Sprintf("Cube: %d", result)
	fmt.Println("Cube goroutine completed")
}

func fibonacci(ch chan string) {
	fmt.Println("Fibonacci goroutine started")
	a, b := 0, 1
	for i := 0; i < 6; i++ {
		ch <- fmt.Sprintf("Fibonacci: %d", a)
		a, b = b, a+b
	}
	fmt.Println("Fibonacci goroutine completed")
}

func main() {
	ch := make(chan string, 8)

	go square(ch)
	go cube(ch)
	go fibonacci(ch)

	for i := 0; i < 8; i++ {
		fmt.Println(<-ch)
	}

	fmt.Println("All results collected in main")
}
