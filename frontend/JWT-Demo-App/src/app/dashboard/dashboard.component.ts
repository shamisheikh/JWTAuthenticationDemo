import { Component, OnInit } from '@angular/core';
import { ProductService } from '../Services/product.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {

  products: string[] = [];

  constructor(private productService: ProductService) { }

  ngOnInit(): void {
   this.loadProducts();
  }
  loadProducts(){
    debugger;
     this.productService.getProducts().subscribe({
      next: data => {
        this.products = data;
       },
      error: err => {
         console.log('Error fetching products', err.message);
         }
    })
  }

}
