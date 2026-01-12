using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000264 RID: 612
	public sealed class Background : ValueType
	{
		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001F9B RID: 8091 RVA: 0x00093FD8 File Offset: 0x000921D8
		// (set) Token: 0x06001F9C RID: 8092 RVA: 0x00094034 File Offset: 0x00092234
		public unsafe Texture2D texture
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_get_texture_Public_get_Texture2D_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654954, XrefRangeEnd = 654962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_set_texture_Public_set_Void_Texture2D_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06001F9D RID: 8093 RVA: 0x00094094 File Offset: 0x00092294
		// (set) Token: 0x06001F9E RID: 8094 RVA: 0x000940F0 File Offset: 0x000922F0
		public unsafe Sprite sprite
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 631516, RefRangeEnd = 631531, XrefRangeStart = 631516, XrefRangeEnd = 631531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654970, RefRangeEnd = 654972, XrefRangeStart = 654962, XrefRangeEnd = 654970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06001F9F RID: 8095 RVA: 0x00094150 File Offset: 0x00092350
		// (set) Token: 0x06001FA0 RID: 8096 RVA: 0x000941AC File Offset: 0x000923AC
		public unsafe RenderTexture renderTexture
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_get_renderTexture_Public_get_RenderTexture_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654980, RefRangeEnd = 654982, XrefRangeStart = 654972, XrefRangeEnd = 654980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_set_renderTexture_Public_set_Void_RenderTexture_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06001FA1 RID: 8097 RVA: 0x0009420C File Offset: 0x0009240C
		// (set) Token: 0x06001FA2 RID: 8098 RVA: 0x00094268 File Offset: 0x00092468
		public unsafe VectorImage vectorImage
		{
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 635087, RefRangeEnd = 635193, XrefRangeStart = 635087, XrefRangeEnd = 635193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_get_vectorImage_Public_get_VectorImage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VectorImage>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654990, RefRangeEnd = 654992, XrefRangeStart = 654982, XrefRangeEnd = 654990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_set_vectorImage_Public_set_Void_VectorImage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x000942C8 File Offset: 0x000924C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655000, RefRangeEnd = 655001, XrefRangeStart = 654992, XrefRangeEnd = 655000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Background FromTexture2D(Texture2D t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_FromTexture2D_Public_Static_Background_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x0009431C File Offset: 0x0009251C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655002, RefRangeEnd = 655003, XrefRangeStart = 655001, XrefRangeEnd = 655002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Background FromRenderTexture(RenderTexture rt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_FromRenderTexture_Public_Static_Background_RenderTexture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x00094370 File Offset: 0x00092570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655004, RefRangeEnd = 655005, XrefRangeStart = 655003, XrefRangeEnd = 655004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Background FromSprite(Sprite s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_FromSprite_Public_Static_Background_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x000943C4 File Offset: 0x000925C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655006, RefRangeEnd = 655007, XrefRangeStart = 655005, XrefRangeEnd = 655006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Background FromVectorImage(VectorImage vi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_FromVectorImage_Public_Static_Background_VectorImage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x00094418 File Offset: 0x00092618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655046, RefRangeEnd = 655047, XrefRangeStart = 655007, XrefRangeEnd = 655046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Background FromObject(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_FromObject_Internal_Static_Background_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x0009446C File Offset: 0x0009266C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655060, RefRangeEnd = 655061, XrefRangeStart = 655047, XrefRangeEnd = 655060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Background lhs, Background rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Background_Background_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x000944E8 File Offset: 0x000926E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655074, RefRangeEnd = 655075, XrefRangeStart = 655061, XrefRangeEnd = 655074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Background lhs, Background rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Background_Background_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x00094564 File Offset: 0x00092764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655075, XrefRangeEnd = 655088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Background other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Background_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000945D8 File Offset: 0x000927D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655088, XrefRangeEnd = 655104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x00094644 File Offset: 0x00092844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655104, RefRangeEnd = 655105, XrefRangeStart = 655104, XrefRangeEnd = 655104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x0009469C File Offset: 0x0009289C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655105, XrefRangeEnd = 655120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000946EC File Offset: 0x000928EC
		// Note: this type is marked as 'beforefieldinit'.
		static Background()
		{
			Il2CppClassPointerStore<Background>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Background");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background>.NativeClassPtr);
			Background.NativeFieldInfoPtr_m_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "m_Texture");
			Background.NativeFieldInfoPtr_m_Sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "m_Sprite");
			Background.NativeFieldInfoPtr_m_RenderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "m_RenderTexture");
			Background.NativeFieldInfoPtr_m_VectorImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "m_VectorImage");
			Background.NativeMethodInfoPtr_get_texture_Public_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666926);
			Background.NativeMethodInfoPtr_set_texture_Public_set_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666927);
			Background.NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666928);
			Background.NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666929);
			Background.NativeMethodInfoPtr_get_renderTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666930);
			Background.NativeMethodInfoPtr_set_renderTexture_Public_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666931);
			Background.NativeMethodInfoPtr_get_vectorImage_Public_get_VectorImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666932);
			Background.NativeMethodInfoPtr_set_vectorImage_Public_set_Void_VectorImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666933);
			Background.NativeMethodInfoPtr_FromTexture2D_Public_Static_Background_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666934);
			Background.NativeMethodInfoPtr_FromRenderTexture_Public_Static_Background_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666935);
			Background.NativeMethodInfoPtr_FromSprite_Public_Static_Background_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666936);
			Background.NativeMethodInfoPtr_FromVectorImage_Public_Static_Background_VectorImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666937);
			Background.NativeMethodInfoPtr_FromObject_Internal_Static_Background_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666938);
			Background.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Background_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666939);
			Background.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Background_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666940);
			Background.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666941);
			Background.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666942);
			Background.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666943);
			Background.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100666944);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x0000679C File Offset: 0x0000499C
		public Background(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x000948E8 File Offset: 0x00092AE8
		public Background()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background>.NativeClassPtr))
		{
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x000948FC File Offset: 0x00092AFC
		// (set) Token: 0x06001FB2 RID: 8114 RVA: 0x00094930 File Offset: 0x00092B30
		public unsafe Texture2D m_Texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_Texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_Texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x00094958 File Offset: 0x00092B58
		// (set) Token: 0x06001FB4 RID: 8116 RVA: 0x0009498C File Offset: 0x00092B8C
		public unsafe Sprite m_Sprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_Sprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_Sprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x000949B4 File Offset: 0x00092BB4
		// (set) Token: 0x06001FB6 RID: 8118 RVA: 0x000949E8 File Offset: 0x00092BE8
		public unsafe RenderTexture m_RenderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_RenderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_RenderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x00094A10 File Offset: 0x00092C10
		// (set) Token: 0x06001FB8 RID: 8120 RVA: 0x00094A44 File Offset: 0x00092C44
		public unsafe VectorImage m_VectorImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_VectorImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_m_VectorImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040015B1 RID: 5553
		private static readonly IntPtr NativeFieldInfoPtr_m_Texture;

		// Token: 0x040015B2 RID: 5554
		private static readonly IntPtr NativeFieldInfoPtr_m_Sprite;

		// Token: 0x040015B3 RID: 5555
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTexture;

		// Token: 0x040015B4 RID: 5556
		private static readonly IntPtr NativeFieldInfoPtr_m_VectorImage;

		// Token: 0x040015B5 RID: 5557
		private static readonly IntPtr NativeMethodInfoPtr_get_texture_Public_get_Texture2D_0;

		// Token: 0x040015B6 RID: 5558
		private static readonly IntPtr NativeMethodInfoPtr_set_texture_Public_set_Void_Texture2D_0;

		// Token: 0x040015B7 RID: 5559
		private static readonly IntPtr NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0;

		// Token: 0x040015B8 RID: 5560
		private static readonly IntPtr NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0;

		// Token: 0x040015B9 RID: 5561
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTexture_Public_get_RenderTexture_0;

		// Token: 0x040015BA RID: 5562
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTexture_Public_set_Void_RenderTexture_0;

		// Token: 0x040015BB RID: 5563
		private static readonly IntPtr NativeMethodInfoPtr_get_vectorImage_Public_get_VectorImage_0;

		// Token: 0x040015BC RID: 5564
		private static readonly IntPtr NativeMethodInfoPtr_set_vectorImage_Public_set_Void_VectorImage_0;

		// Token: 0x040015BD RID: 5565
		private static readonly IntPtr NativeMethodInfoPtr_FromTexture2D_Public_Static_Background_Texture2D_0;

		// Token: 0x040015BE RID: 5566
		private static readonly IntPtr NativeMethodInfoPtr_FromRenderTexture_Public_Static_Background_RenderTexture_0;

		// Token: 0x040015BF RID: 5567
		private static readonly IntPtr NativeMethodInfoPtr_FromSprite_Public_Static_Background_Sprite_0;

		// Token: 0x040015C0 RID: 5568
		private static readonly IntPtr NativeMethodInfoPtr_FromVectorImage_Public_Static_Background_VectorImage_0;

		// Token: 0x040015C1 RID: 5569
		private static readonly IntPtr NativeMethodInfoPtr_FromObject_Internal_Static_Background_Object_0;

		// Token: 0x040015C2 RID: 5570
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Background_Background_0;

		// Token: 0x040015C3 RID: 5571
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Background_Background_0;

		// Token: 0x040015C4 RID: 5572
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Background_0;

		// Token: 0x040015C5 RID: 5573
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040015C6 RID: 5574
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040015C7 RID: 5575
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
