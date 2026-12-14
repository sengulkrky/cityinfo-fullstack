import { inject, Service } from '@angular/core';
import { map, Observable } from 'rxjs';
import { PagedResult, Pagination } from '../../models/pagination.model';
import { City, CityRequest, CityWithoutPointsOfInterest } from '../../models/city.model';
import { environment } from '../../../environments/environment';
import { HttpClient, httpResource, HttpResourceRef } from '@angular/common/http';

@Service()
export class CityService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/cities`;

  getCities(
    searchQuery = '',
    continent = '',
    orderBy = 'name',
    pageNumber = 1,
    pageSize = 10,
  ): Observable<PagedResult<CityWithoutPointsOfInterest>> {
    const params: Record<string, string | number> = { orderBy, pageNumber, pageSize };

    if (searchQuery.trim()) {
      params['searchQuery'] = searchQuery.trim();
    }

    if (continent) {
      params['continent'] = continent;
    }

    return this.http
      .get<CityWithoutPointsOfInterest[]>(this.baseUrl, { params, observe: 'response' })
      .pipe(
        map((response) => ({
          items: response.body ?? [],
          pagination: JSON.parse(response.headers.get('X-Pagination') ?? '{}') as Pagination,
        })),
      );
  }

  getCity(id: () => number | undefined): HttpResourceRef<City | undefined> {
    return httpResource<City>(() => {
      const cityId = id();
      if (cityId === undefined) {
        return undefined;
      }
      return {
        url: `${this.baseUrl}/${cityId}`,
        params: { includePointsOfInterest: true },
      };
    });
  }

  createCity(request: CityRequest): Observable<CityWithoutPointsOfInterest> {
    return this.http.post<CityWithoutPointsOfInterest>(this.baseUrl, request);
  }

  updateCity(cityId: number, request: CityRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${cityId}`, request);
  }

  deleteCity(cityId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${cityId}`);
  }
}
