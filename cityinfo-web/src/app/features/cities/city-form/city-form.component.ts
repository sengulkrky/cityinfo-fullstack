import { Component, computed, inject, input, linkedSignal } from '@angular/core';
import { CityService } from '../../../core/services/city.service';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import {
  form,
  FormField,
  FormRoot,
  maxLength,
  required,
  schema,
  validate,
} from '@angular/forms/signals';
import { CityRequest, CONTINENTS } from '../../../models/city.model';
import { firstValueFrom } from 'rxjs';

interface CityFormModel {
  name: string;
  country: string;
  continent: string;
  description: string;
}

@Component({
  imports: [FormRoot, FormField, RouterLink],
  selector: 'app-city-form',
  styleUrl: './city-form.component.css',
  templateUrl: './city-form.component.html',
})
export class CityFormComponent {
  private readonly cityService = inject(CityService);
  private readonly router = inject(Router);

  readonly id = input(undefined, {
    transform: (value: string | undefined) => (value ? Number(value) : undefined),
  });

  protected readonly continents = CONTINENTS;
  protected readonly isEdit = computed(() => this.id() !== undefined);
  protected readonly cityResource = this.cityService.getCity(() => this.id());

  protected readonly backLink = computed(() => {
    const id = this.id();
    return id === undefined ? [`/cities`] : [`/cities`, id];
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
    return 'Something went wrong. Please try again later.';
  });

  protected readonly cityModel = linkedSignal<CityFormModel>(() => {
    const city = this.cityResource.hasValue() ? this.cityResource.value() : undefined;
    return {
      name: city?.name ?? '',
      country: city?.country ?? '',
      continent: city?.continent ?? '',
      description: city?.description ?? '',
    };
  });

  protected readonly cityForm = form(
    this.cityModel,
    (schema) => {
      required(schema.name, { message: 'Name is required.' });
      validate(schema.name, ({ value }) => {
        if (value() !== '' && value().trim() === '') {
          return { kind: 'whitespace', message: 'Name cannot be only spaces.' };
        }
        return undefined;
      });
      maxLength(schema.name, 50, { message: 'Name can be at most 50 characters.' });

      required(schema.country, { message: 'Country is required.' });
      validate(schema.country, ({ value }) => {
        if (value() !== '' && value().trim() === '') {
          return { kind: 'whitespace', message: 'Country cannot be only spaces.' };
        }
        return undefined;
      });
      maxLength(schema.country, 60, { message: 'Country can be at most 60 characters.' });

      required(schema.continent, { message: 'Choose a continent.' });

      maxLength(schema.description, 200, { message: 'Description can be at most 200 characters.' });
    },
    {
      submission: {
        action: async (field) => {
          const value = field().value();

          const request: CityRequest = {
            name: value.name.trim(),
            country: value.country.trim(),
            continent: value.continent,
            description: value.description.trim() || null,
          };

          try {
            const id = this.id();

            if (id === undefined) {
              const created = await firstValueFrom(this.cityService.createCity(request));
              this.router.navigate(['/cities', created.id]);
            } else {
              await firstValueFrom(this.cityService.updateCity(id, request));
              this.router.navigate(['/cities', id]);
            }
            return;
          } catch (error) {
            if (error instanceof HttpErrorResponse && error.status === 409) {
              return { kind: 'duplicateName', message: 'A city with this name already exists.' };
            }
            return { kind: 'serverError', message: 'Could not save the city. Please try again.' };
          }
        },
      },
    },
  );
}
