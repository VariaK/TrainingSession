import { Component, signal } from '@angular/core';
import { ProductModel } from '../../Models/product.model';
import { ProductApiService } from '../../services/product.api.service';
import { Router } from '@angular/router';
@Component({
  selector: 'app-products',
  imports: [],
  standalone: true,
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products {
  products = signal<ProductModel[]>([]);
  loading = signal(true);

  constructor(private productAPIService: ProductApiService, private router: Router){
    this.productAPIService.getProductsFromDummyJson().subscribe({
      next:(response :any) =>{
        // console.log(response.products);
        this.products.set(response.products);
      },
      error:(e)=>{
        console.error(e);
      },
      complete:()=>{
        console.log(" Request Completed. got all products.");
        this.loading.set(false);
    }
      });
  }
  viewProduct(id:number){
    this.router.navigate(['/products',id]);
  }

}
