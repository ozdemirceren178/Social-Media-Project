using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Constants
{
    public class Messages
    {
        public static string Article_add = "Paylaşım yapıldı";
        public static string UsersListed;
        public static string Articles_Listed;
        public static string Article_Listed;
        public static string Article_Edit = "Paylaşım Düzenlendi";
        public static string Article_Deleted = "içerik silindi";

        public static string Comment_add;
        public static string Comment_delete;
        public static string Comment_update;
        public static string comments_listed;
        public static string comment_listed;
        public static string Topic_add;
        public static string Topic_deleted;
        public static string Topic_update;
        public static string Topics_listed;
        public static string Topic_listed;
        public static string PasswordError = "Şifre hatalı";
        public static string UserRegistered;
        public static string UserNotFound;
        public static string UserListed = "Kullanıcılar Listelendi";
        public static string SuccessfullLogin;
        public static string UserExist;
        public static string UserNotExist;
        public static string UserEmailExist = "Bu e-posta kullanılıyor";

        public static string userEmailNotAvailable;
        public static string UserUpdated;
        public static string UserClaimNotFound;
  
    public static string ErrorDeletingImage = "görsel silinemedi";
        public static string UserImageDeleted = "kullanıcı görseli silindi";
        public static string NoPictureOfTheUser = "kullanıcı görseli yok";
        public static string UserImagesListed = "Kullanıcı görselleri listeledi";
        public static string UserImageListed = "Kullanıcı görseli listelendi";
        public static string ErrorUpdatingImage = "Görsel güncellenirken bir hata oluştu";
        public static string UserImageUpdated = "Kullanıcı görseli güncellendi";
        public static string UserImageIdNotExist ="Kullanıcı görseli bulunamadı"; 
 
        public static string UserDeleted = "Kullanıcı silindi ";
        public static string UserAdd = "Kullanıcı eklendi ";
        public static string? AuthorizationDenied = "Bu işlem için yetkiniz yok ";
        public static string ArticleWithDetailListed = "Paylaşımlar ve yorumları listelendi";
        public static string GetDefaultImage = "varsayılan görsel getirildi";
        public static string UserImageAdded = "kullanıcı görseli eklendi";
        public static string Article_delete { get; set; }
        public static string Article_update { get; set; }
        public static string UserImageLimitExceeded { get; internal set; }

        public static string SendVerifyCode = " E-posta adresinize doğrulama Kodu gönderildi";
        public static string VerifyCodesDeleted = "Doğrulama kodu silindi";
        public static string CodeNotFound = "KOd bulunamadı";
        public static string VerificationSuccessfull = "Kod doğrulama başarılı, şifre güncelleme sayfasına yönlendiriliyorsunuz";
        public static string PasswordChanged = "Şifre başarıyla güncellendi, ana sayfaya yönlendiriliyorsunuz";
        public static string ClaimAdd = "Yetki Eklendi";
        public static string ClaimsListed = "Yetkiler listelendi";
        public static string UserClaimAdd = "Kullanıcıya Yetki Eklendi";
        public static string UserClaimslisted = "Kullanıcı Yetkileri Listelendi";
        public static string UserClaimUpdate = "Kullanıcıya ait yetki güncellendi";
        public static string ClaimDeleted = "Yetki silindi";
        public static string UserClaimDeleted = "Kullanıcı Yetkisi Kaldırıldı";
        public static string UserImageIdExist;
        public static string ArticleNotFound;
        public static string CommentNotFound;
        public static string ClaimExist;
        public static string ClaimNotFound;
        public static string TopicNotFound;
        public static string UserClaimExist;
        internal static string FalseComment;
        internal static string Comments_Listed;
        internal static string ClaimUpdate;
        internal static string ClaimListed;
        internal static string Topics_Listed;
        internal static string Topic_Listed;
        internal static string UserClaimAdded;
        internal static string UserClaimDelete;
        internal static string UsersClaimsListed;

    }
}
