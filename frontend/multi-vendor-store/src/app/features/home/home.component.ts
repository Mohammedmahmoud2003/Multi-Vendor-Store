import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { SiteBanner } from '../../core/models/admin.model';
import { BannerService } from '../../services/banner.service';
import { AuthService } from '../../services/auth.service';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { ProductService } from '../../services/product.service';
import { Product } from '../../core/models/product.model';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, MatButtonModule, MatIconModule, ProductCardComponent, LoadingSpinnerComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly bannerService = inject(BannerService);
  readonly auth = inject(AuthService);

  readonly loading = signal(true);
  readonly featuredProducts = signal<Product[]>([]);
  readonly banners = signal<SiteBanner[]>([]);
  readonly activeBannerIndex = signal(0);

  ngOnInit(): void {
    this.bannerService.getActive().subscribe({
      next: (b) => this.banners.set(b),
      error: () => this.banners.set([])
    });

    this.productService
      .search({ pageNumber: 1, pageSize: 8, isFeatured: true, sortBy: 'createdAt', sortDescending: true })
      .subscribe({
        next: (result) => {
          this.featuredProducts.set(result.items);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
  }

  currentBanner(): SiteBanner | null {
    const list = this.banners();
    if (list.length === 0) return null;
    return list[this.activeBannerIndex() % list.length];
  }

  nextBanner(): void {
    const len = this.banners().length;
    if (len > 0) {
      this.activeBannerIndex.update((i) => (i + 1) % len);
    }
  }

  bannerImageUrl(url: string): string {
    if (url.startsWith('http://') || url.startsWith('https://')) {
      return url;
    }
    const base = (environment.mediaHost ?? environment.apiHost).replace(/\/$/, '');
    return `${base}${url.startsWith('/') ? url : '/' + url}`;
  }
}
