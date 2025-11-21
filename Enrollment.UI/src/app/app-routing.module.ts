import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { AppRoutingModule } from './app-routing.module';

import { AppComponent } from './app.component';
import { EnrollmentFormComponent } from './components/enrollment-form/enrollment-form.component';
import { EnrollmentListComponent } from './components/enrollment-list/enrollment-list.component';

@NgModule({
  declarations: [
    AppComponent,
    EnrollmentFormComponent,
    EnrollmentListComponent
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule,
    AppRoutingModule
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }