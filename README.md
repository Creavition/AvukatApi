# Avukat Uygulaması Backend API

Bu proje, avukat ofisi yönetimi için geliştirilmiş bir RESTful API'dir. Kullanıcı yetkilendirme ve rol yönetimi özelliklerine sahiptir.

## Özellikler

### Kullanıcı Rolleri
- **Müdür (6)**: En yüksek yetki
- **Avukat (1)**: Yönetici yetkisi
- **Stajyer Avukat (2)**: Sınırlı yetki
- **Ofis Asistanı (3)**: Destek personeli
- **Muhasebe Personeli (4)**: Mali işler
- **Sadece Görüntüleme (5)**: Salt okunur erişim

### Yetki Sistemi

#### Müdür Rolü (6)
- ✅ Tüm kullanıcıların rollerini değiştirebilir
- ✅ Kendi rolünü değiştirebilir
- ✅ Tüm kullanıcıları silebilir (diğer müdürler dahil)
- ❌ Diğer müdürlerin rollerini değiştiremez (sadece silebilir)

#### Avukat Rolü (1)
- ✅ Müdür dışındaki tüm rollerin kullanıcılarının rollerini değiştirebilir
- ❌ Kendi rolünü değiştiremez
- ❌ Müdür rolündeki kullanıcıların rollerini değiştiremez
- ❌ Hiçbir kullanıcıyı müdür rolüne geçiremez
- ❌ Kullanıcıları silemez

#### Diğer Roller (2, 3, 4, 5)
- ❌ Kendi rollerini değiştiremez
- ❌ Başka kullanıcıların rollerini değiştiremez
- ❌ Kullanıcıları silemez

## API Endpoints

### Auth Controller (`/api/auth`)

#### POST `/api/auth/register`
Yeni kullanıcı kaydı
```json
{
  "adSoyad": "Kullanıcı Adı",
  "email": "user@example.com", 
  "sifre": "password123",
  "userRoleId": 1
}
```

#### POST `/api/auth/login`
Kullanıcı girişi
```json
{
  "email": "user@example.com",
  "sifre": "password123"
}
```

#### GET `/api/auth/profile`
Mevcut kullanıcı profili (JWT token gerekli)

#### GET `/api/auth/roles`
Kullanılabilir roller listesi

### User Management Controller (`/api/usermanagement`)

#### GET `/api/usermanagement/users`
Tüm kullanıcıları listeler (Müdür/Avukat yetkisi gerekli)

#### PUT `/api/usermanagement/update-role`
Kullanıcı rolünü günceller
```json
{
  "userId": 2,
  "newRoleId": 3
}
```

#### DELETE `/api/usermanagement/delete-user/{userId}`
Kullanıcıyı siler (Sadece müdür yetkisi)

#### GET `/api/usermanagement/can-update-role/{targetUserId}/{newRoleId}`
Rol güncelleme yetkisi kontrolü

#### GET `/api/usermanagement/can-delete-user/{targetUserId}`
Kullanıcı silme yetkisi kontrolü

## Teknolojiler

- **.NET 9.0**
- **Entity Framework Core**
- **SQL Server**
- **JWT Authentication**
- **BCrypt** (şifre hashleme)
- **AutoMapper** (isteğe bağlı)

## Kurulum

1. Repository'yi klonlayın:
```bash
git clone <repository-url>
cd AvukatApi
```

2. Bağımlılıkları yükleyin:
```bash
dotnet restore
```

3. Veritabanı bağlantı stringini `appsettings.json` dosyasında güncelleyin:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=AvukatDb;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

4. Migration'ları uygulayın:
```bash
dotnet ef database update
```

5. Uygulamayı çalıştırın:
```bash
dotnet run
```

Uygulama `http://localhost:5297` adresinde çalışacaktır.

## Test

HTTP istekleri için `AvukatApi.http` dosyasını kullanabilirsiniz. Bu dosya Visual Studio Code REST Client uzantısı ile kullanılabilir.

### Test Senaryoları

1. **Müdür olarak kayıt ol ve giriş yap**
2. **Diğer rollerde kullanıcılar oluştur**
3. **Rol değiştirme işlemlerini test et**
4. **Yetki kontrollerini doğrula**

## Güvenlik

- Şifreler BCrypt ile hashlenmiştir
- JWT token ile authentication
- Role-based authorization
- Soft delete (kullanıcılar silinmez, pasif hale getirilir)

## Lisans

Bu proje MIT lisansı altında lisanslanmıştır.
