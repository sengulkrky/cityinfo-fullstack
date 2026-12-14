import { Component, computed, inject, signal } from '@angular/core';
import { CityService } from '../../../core/services/city.service';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { CONTINENTS } from '../../../models/city.model';

@Component({
  imports: [RouterLink],
  selector: 'app-city-list',
  styleUrl: './city-list.component.css',
  templateUrl: './city-list.component.html',
})
export class CityListComponent {
  private readonly cityService = inject(CityService);

  private readonly pageSize = 12;

  protected readonly continents = CONTINENTS;

  protected readonly searchQuery = signal('');
  protected readonly continent = signal('');
  protected readonly pageNumber = signal(1);

  protected readonly citiesResource = rxResource({
    params: () => ({
      search: this.searchQuery(),
      continent: this.continent(),
      page: this.pageNumber(),
    }),
    stream: ({ params }) =>
      this.cityService.getCities(params.search, params.continent, params.page, this.pageSize),
  });

  protected readonly pagination = computed(() =>
    this.citiesResource.hasValue() ? this.citiesResource.value()?.pagination : undefined,
  );
  protected readonly isFirstPage = computed(() => this.pageNumber() <= 1);
  protected readonly isLastPage = computed(
    () => this.pageNumber() >= (this.pagination()?.totalPageCount ?? 1),
  );

  protected search(event: Event, query: string): void {
    event.preventDefault();
    this.searchQuery.set(query.trim());
    this.pageNumber.set(1);
  }

  protected filterByContinent(continent: string): void {
    this.continent.set(continent);
    this.pageNumber.set(1);
  }

  protected clearSearch(): void {
    this.searchQuery.set('');
    this.pageNumber.set(1);
  }

  protected previousPage(): void {
    this.pageNumber.update((n) => n - 1);
  }

  protected nextPage(): void {
    this.pageNumber.update((n) => n + 1);
  }
}
