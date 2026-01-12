using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000003 RID: 3
	public sealed class ApplyToMaterial : ApplyToBase
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002890 File Offset: 0x00000A90
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000028E8 File Offset: 0x00000AE8
		public unsafe Texture2D DefaultTexture
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_get_DefaultTexture_Public_get_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055405, XrefRangeEnd = 1055410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_set_DefaultTexture_Public_set_Void_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002944 File Offset: 0x00000B44
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000299C File Offset: 0x00000B9C
		public unsafe Material Material
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_get_Material_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055410, XrefRangeEnd = 1055415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_set_Material_Public_set_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000029F8 File Offset: 0x00000BF8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002A44 File Offset: 0x00000C44
		public unsafe string TexturePropertyName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_get_TexturePropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055415, XrefRangeEnd = 1055419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_set_TexturePropertyName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002AA0 File Offset: 0x00000CA0
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public unsafe Vector2 Offset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_get_Offset_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_set_Offset_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002B44 File Offset: 0x00000D44
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002B94 File Offset: 0x00000D94
		public unsafe Vector2 Scale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_get_Scale_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_set_Scale_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002BE8 File Offset: 0x00000DE8
		[CallerCount(0)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002C2C File Offset: 0x00000E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055419, XrefRangeEnd = 1055454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Apply()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_Apply_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002C70 File Offset: 0x00000E70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1055470, RefRangeEnd = 1055472, XrefRangeStart = 1055454, XrefRangeEnd = 1055470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyMapping(Texture texture, bool requiresYFlip, int plane = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiresYFlip;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref plane;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_ApplyMapping_Private_Void_Texture_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002CF0 File Offset: 0x00000EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055472, XrefRangeEnd = 1055483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SaveProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_SaveProperties_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002D34 File Offset: 0x00000F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055483, XrefRangeEnd = 1055491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr_RestoreProperties_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002D78 File Offset: 0x00000F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055491, XrefRangeEnd = 1055504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ApplyToMaterial()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToMaterial.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002DC4 File Offset: 0x00000FC4
		// Note: this type is marked as 'beforefieldinit'.
		static ApplyToMaterial()
		{
			Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "ApplyToMaterial");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr);
			ApplyToMaterial.NativeFieldInfoPtr__defaultTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_defaultTexture");
			ApplyToMaterial.NativeFieldInfoPtr__material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_material");
			ApplyToMaterial.NativeFieldInfoPtr__texturePropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_texturePropertyName");
			ApplyToMaterial.NativeFieldInfoPtr__offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_offset");
			ApplyToMaterial.NativeFieldInfoPtr__scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_scale");
			ApplyToMaterial.NativeFieldInfoPtr__lastTextureApplied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_lastTextureApplied");
			ApplyToMaterial.NativeFieldInfoPtr__propTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_propTexture");
			ApplyToMaterial.NativeFieldInfoPtr__originalTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_originalTexture");
			ApplyToMaterial.NativeFieldInfoPtr__originalScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_originalScale");
			ApplyToMaterial.NativeFieldInfoPtr__originalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, "_originalOffset");
			ApplyToMaterial.NativeMethodInfoPtr_get_DefaultTexture_Public_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663306);
			ApplyToMaterial.NativeMethodInfoPtr_set_DefaultTexture_Public_set_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663307);
			ApplyToMaterial.NativeMethodInfoPtr_get_Material_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663308);
			ApplyToMaterial.NativeMethodInfoPtr_set_Material_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663309);
			ApplyToMaterial.NativeMethodInfoPtr_get_TexturePropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663310);
			ApplyToMaterial.NativeMethodInfoPtr_set_TexturePropertyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663311);
			ApplyToMaterial.NativeMethodInfoPtr_get_Offset_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663312);
			ApplyToMaterial.NativeMethodInfoPtr_set_Offset_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663313);
			ApplyToMaterial.NativeMethodInfoPtr_get_Scale_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663314);
			ApplyToMaterial.NativeMethodInfoPtr_set_Scale_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663315);
			ApplyToMaterial.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663316);
			ApplyToMaterial.NativeMethodInfoPtr_Apply_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663317);
			ApplyToMaterial.NativeMethodInfoPtr_ApplyMapping_Private_Void_Texture_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663318);
			ApplyToMaterial.NativeMethodInfoPtr_SaveProperties_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663319);
			ApplyToMaterial.NativeMethodInfoPtr_RestoreProperties_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663320);
			ApplyToMaterial.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToMaterial>.NativeClassPtr, 100663321);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002FFC File Offset: 0x000011FC
		public ApplyToMaterial(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00003008 File Offset: 0x00001208
		// (set) Token: 0x06000033 RID: 51 RVA: 0x0000303C File Offset: 0x0000123C
		public unsafe Texture2D _defaultTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__defaultTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__defaultTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003064 File Offset: 0x00001264
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003098 File Offset: 0x00001298
		public unsafe Material _material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000030C0 File Offset: 0x000012C0
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000030E9 File Offset: 0x000012E9
		public unsafe string _texturePropertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__texturePropertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__texturePropertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003110 File Offset: 0x00001310
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00003138 File Offset: 0x00001338
		public unsafe Vector2 _offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__offset)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000315C File Offset: 0x0000135C
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00003184 File Offset: 0x00001384
		public unsafe Vector2 _scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__scale)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000031A8 File Offset: 0x000013A8
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000031DC File Offset: 0x000013DC
		public unsafe Texture _lastTextureApplied
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__lastTextureApplied);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__lastTextureApplied), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003204 File Offset: 0x00001404
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003236 File Offset: 0x00001436
		public LazyShaderProperty _propTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__propTexture);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__propTexture), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000326C File Offset: 0x0000146C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000032A0 File Offset: 0x000014A0
		public unsafe Texture _originalTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__originalTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__originalTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000032C8 File Offset: 0x000014C8
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000032F0 File Offset: 0x000014F0
		public unsafe Vector2 _originalScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__originalScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__originalScale)) = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003314 File Offset: 0x00001514
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000333C File Offset: 0x0000153C
		public unsafe Vector2 _originalOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__originalOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToMaterial.NativeFieldInfoPtr__originalOffset)) = value;
			}
		}

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr__defaultTexture;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr__material;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr__texturePropertyName;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr__offset;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr__scale;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr__lastTextureApplied;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr__propTexture;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr__originalTexture;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr__originalScale;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr__originalOffset;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultTexture_Public_get_Texture2D_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultTexture_Public_set_Void_Texture2D_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_get_Material_Public_get_Material_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_set_Material_Public_set_Void_Material_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_get_TexturePropertyName_Public_get_String_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_set_TexturePropertyName_Public_set_Void_String_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_get_Offset_Public_get_Vector2_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_set_Offset_Public_set_Void_Vector2_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_get_Scale_Public_get_Vector2_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_set_Scale_Public_set_Void_Vector2_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Void_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_ApplyMapping_Private_Void_Texture_Boolean_Int32_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_SaveProperties_Protected_Virtual_Void_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_RestoreProperties_Protected_Virtual_Void_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
