package main
import "fmt"
       "errors"

type Item struct{
	Id int
	name string
	Quantity int
	price float64
}
type Inventory struct {
	Items []Item
}

func (inv *Inventory) AddItem(item Item) error {

	if item.ID <= 0 || strings.TrimSpace(item.Name) == "" ||
		item.Quantity <= 0 || item.Price < 0 {
		return errors.New("invalid item details")
	}
	func (inv *Inventory) RemoveItem(id int) error {

	for i, item := range inv.Items {
		if item.ID == id {
			inv.Items = append(inv.Items[:i], inv.Items[i+1:]...)
			return nil
		}
	}

	return errors.New("item not found")
}