import { Component, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductApiService } from '../../services/product.api.service';

@Component({
  selector: 'app-product-details',
  imports: [],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css',
})
export class ProductDetails {
  product = signal<any>(null);
  loading = signal(true);

  constructor(private route: ActivatedRoute,
      private router: Router,
    private productAPIService: ProductApiService){
      const id = Number(this.route.snapshot.paramMap.get('id'));
      
      this.productAPIService.getProductById(id).subscribe({
        next:(response)=>{this.product.set(response);},
        error:(e)=>{console.error(e);},
        complete:()=>{console.log(" Request Completed. got product detail"); this.loading.set(false);}
      });
    }

    goBack(){
      this.router.navigate(['/products'])
    }
  
}
