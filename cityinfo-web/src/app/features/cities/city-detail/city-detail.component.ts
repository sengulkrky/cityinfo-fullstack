import { Component, computed, inject, input, numberAttribute, signal } from '@angular/core';
import { CityService } from '../../../core/services/city.service';
import { PointOfInterestService } from '../../../core/services/point-of-interest.service';
import { firstValueFrom } from 'rxjs';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  imports: [RouterLink],
  selector: 'app-city-detail',
  styleUrl: './city-detail.component.css',
  templateUrl: './city-detail.component.html',
})
export class CityDetailComponent {
  private readonly cityService = inject(CityService);
  private readonly pointsOfInterestService = inject(PointOfInterestService);

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly isAdmin = this.authService.isAdmin;

  protected async deleteCity(cityName: string): Promise<void> {
    if (!confirm(`Are you sure you want to delete ${cityName} and all its points of interest?`)) {
      return;
    }

    this.deleteError.set(null);

    try {
      await firstValueFrom(this.cityService.deleteCity(this.id()));
      this.router.navigate(['/cities']);
    } catch (error) {
      if (error instanceof HttpErrorResponse && error.status === 403) {
        this.deleteError.set('Only admins can delete cities.');
      } else {
        this.deleteError.set(`Could not delete ${cityName}. Please try again.`);
      }
    }
  }

  readonly id = input.required<number, string>({ transform: numberAttribute });

  protected readonly cityResource = this.cityService.getCity(this.id);

  protected readonly deleteError = signal<string | null>(null);

  protected readonly isNotFound = computed(() => {
    const error = this.cityResource.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });

  protected readonly errorMessage = computed(() => {
    const error = this.cityResource.error();

    if (error instanceof HttpErrorResponse) {
      if (error.status === 404) {
        return 'City not found.';
      }
      if (error.status === 0) {
        return 'Cannot reach the server. Please try again later.';
      }
    }
    return 'Something went wrong. Please try again.';
  });

  protected async deletePointOfInterest(poiId: number, poiName: string): Promise<void> {
    if (!confirm(`Are you sure you want to delete ${poiName}?`)) {
      return;
    }

    this.deleteError.set(null);

    try {
      await firstValueFrom(this.pointsOfInterestService.deletePointOfInterest(this.id(), poiId));
      this.cityResource.reload();
    } catch {
      this.deleteError.set(`Could not delete ${poiName}. Please try again.`);
    }
  }
}
