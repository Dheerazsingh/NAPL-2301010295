package main

import "fmt"

func main() {
	var n int
	fmt.Scan(&n)

	a := make([]int, n)

	for i := 0; i < n; i++ {
		fmt.Scan(&a[i])
	}

	fmt.Println("Slice:", a)

	min, max := a[0], a[0]
	m := make(map[int]int)

	for _, v := range a {
		if v < min {
			min = v
		}
		if v > max {
			max = v
		}
		m[v]++
	}

	fmt.Println("Smallest:", min)
	fmt.Println("Largest:", max)

	for k, v := range m {
		fmt.Println(k, ":", v)
	}

	var i int
	fmt.Scan(&i)

	if i < 0 || i >= len(a) {
		fmt.Println("Invalid index")
	} else {
		a = append(a[:i], a[i+1:]...)
		fmt.Println("Updated slice:", a)
	}
}
