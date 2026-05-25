import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { ProductListComponent } from './features/customer/product-list/product-list.component';
import { CartComponent } from './features/customer/cart/cart.component';
import { CheckoutComponent } from './features/customer/checkout/checkout.component';
import { OrderHistoryComponent } from './features/customer/order-history/order-history.component';
import { DashboardComponent } from './features/admin/dashboard/dashboard.component';
import { OrdersComponent } from './features/staff/orders/orders.component';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', component: ProductListComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'cart', component: CartComponent, canActivate: [authGuard] },
  { path: 'checkout', component: CheckoutComponent, canActivate: [authGuard] },
  { path: 'order-history', component: OrderHistoryComponent, canActivate: [authGuard] },
  { path: 'admin', component: DashboardComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'staff', component: OrdersComponent, canActivate: [authGuard], data: { roles: ['Staff', 'Admin'] } },
  { path: '**', redirectTo: '' }
];
