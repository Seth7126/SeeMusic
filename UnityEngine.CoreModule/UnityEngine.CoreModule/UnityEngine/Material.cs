using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000326 RID: 806
	public class Material : Object
	{
		// Token: 0x06000FAE RID: 4014 RVA: 0x0002B5B0 File Offset: 0x000297B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765865, XrefRangeEnd = 765867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateWithShader(Material self, Shader shader)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_CreateWithShader_Private_Static_Void_Material_Shader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0002B614 File Offset: 0x00029814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765867, XrefRangeEnd = 765869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateWithMaterial(Material self, Material source)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_CreateWithMaterial_Private_Static_Void_Material_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0002B678 File Offset: 0x00029878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765869, XrefRangeEnd = 765871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateWithString(Material self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_CreateWithString_Private_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0002B6C4 File Offset: 0x000298C4
		[CallerCount(74)]
		[CachedScanResults(RefRangeStart = 765877, RefRangeEnd = 765951, XrefRangeStart = 765871, XrefRangeEnd = 765877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material(Shader shader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Material>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr__ctor_Public_Void_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0002B728 File Offset: 0x00029928
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 765957, RefRangeEnd = 765977, XrefRangeStart = 765951, XrefRangeEnd = 765957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material(Material source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Material>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr__ctor_Public_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0002B78C File Offset: 0x0002998C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765977, XrefRangeEnd = 765983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material(string contents)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Material>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(contents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0002B7F0 File Offset: 0x000299F0
		// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x0002B848 File Offset: 0x00029A48
		public unsafe Shader shader
		{
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 765985, RefRangeEnd = 766036, XrefRangeStart = 765983, XrefRangeEnd = 765985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_shader_Public_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 766048, RefRangeEnd = 766049, XrefRangeStart = 766036, XrefRangeEnd = 766048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_shader_Public_set_Void_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0002B8A4 File Offset: 0x00029AA4
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0002B8F4 File Offset: 0x00029AF4
		public unsafe Color color
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 766058, RefRangeEnd = 766092, XrefRangeStart = 766049, XrefRangeEnd = 766058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_color_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(86)]
			[CachedScanResults(RefRangeStart = 766101, RefRangeEnd = 766187, XrefRangeStart = 766092, XrefRangeEnd = 766101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0002B948 File Offset: 0x00029B48
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0002B9A0 File Offset: 0x00029BA0
		public unsafe Texture mainTexture
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 766195, RefRangeEnd = 766204, XrefRangeStart = 766187, XrefRangeEnd = 766195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_mainTexture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 766212, RefRangeEnd = 766237, XrefRangeStart = 766204, XrefRangeEnd = 766212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_mainTexture_Public_set_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0002B9FC File Offset: 0x00029BFC
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0002BA4C File Offset: 0x00029C4C
		public unsafe Vector2 mainTextureOffset
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766237, XrefRangeEnd = 766245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_mainTextureOffset_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766245, XrefRangeEnd = 766254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_mainTextureOffset_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0002BAA0 File Offset: 0x00029CA0
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0002BAF0 File Offset: 0x00029CF0
		public unsafe Vector2 mainTextureScale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766254, XrefRangeEnd = 766262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_mainTextureScale_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766262, XrefRangeEnd = 766271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_mainTextureScale_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0002BB44 File Offset: 0x00029D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766271, XrefRangeEnd = 766273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetFirstPropertyNameIdByAttribute(UnityEngine.Rendering.ShaderPropertyFlags attributeFlag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attributeFlag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetFirstPropertyNameIdByAttribute_Private_Int32_ShaderPropertyFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0002BBA8 File Offset: 0x00029DA8
		[CallerCount(91)]
		[CachedScanResults(RefRangeStart = 766275, RefRangeEnd = 766366, XrefRangeStart = 766273, XrefRangeEnd = 766275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasProperty(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_HasProperty_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0002BC0C File Offset: 0x00029E0C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 766370, RefRangeEnd = 766379, XrefRangeStart = 766366, XrefRangeEnd = 766370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasProperty(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_HasProperty_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0002E6C1 File Offset: 0x0002C8C1
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x0002BC74 File Offset: 0x00029E74
		public unsafe int renderQueue
		{
			get
			{
				return Material.get_renderQueueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 766381, RefRangeEnd = 766402, XrefRangeStart = 766379, XrefRangeEnd = 766381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_renderQueue_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x0002BCC8 File Offset: 0x00029EC8
		public unsafe int rawRenderQueue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 766404, RefRangeEnd = 766406, XrefRangeStart = 766402, XrefRangeEnd = 766404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_rawRenderQueue_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0002BD18 File Offset: 0x00029F18
		[CallerCount(97)]
		[CachedScanResults(RefRangeStart = 766408, RefRangeEnd = 766505, XrefRangeStart = 766406, XrefRangeEnd = 766408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_EnableKeyword_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0002BD74 File Offset: 0x00029F74
		[CallerCount(112)]
		[CachedScanResults(RefRangeStart = 766507, RefRangeEnd = 766619, XrefRangeStart = 766505, XrefRangeEnd = 766507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_DisableKeyword_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0002BDD0 File Offset: 0x00029FD0
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0002BE20 File Offset: 0x0002A020
		public unsafe bool enableInstancing
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 766621, RefRangeEnd = 766625, XrefRangeStart = 766619, XrefRangeEnd = 766621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_enableInstancing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 766627, RefRangeEnd = 766630, XrefRangeStart = 766625, XrefRangeEnd = 766627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_enableInstancing_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0002BE74 File Offset: 0x0002A074
		public unsafe int passCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 766632, RefRangeEnd = 766633, XrefRangeStart = 766630, XrefRangeEnd = 766632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_passCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0002BEC4 File Offset: 0x0002A0C4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 766635, RefRangeEnd = 766645, XrefRangeStart = 766633, XrefRangeEnd = 766635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindPass(string passName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(passName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_FindPass_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0002BF2C File Offset: 0x0002A12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766645, XrefRangeEnd = 766647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTagImpl(string tag, bool currentSubShaderOnly, string defaultValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentSubShaderOnly;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTagImpl_Private_String_String_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0002BFBC File Offset: 0x0002A1BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 766651, RefRangeEnd = 766654, XrefRangeStart = 766647, XrefRangeEnd = 766651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTag(string tag, bool searchFallbacks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchFallbacks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTag_Public_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0002C034 File Offset: 0x0002A234
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 766656, RefRangeEnd = 766664, XrefRangeStart = 766654, XrefRangeEnd = 766656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetPass(int pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pass;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetPass_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0002C098 File Offset: 0x0002A298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 766666, RefRangeEnd = 766667, XrefRangeStart = 766664, XrefRangeEnd = 766666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyPropertiesFromMaterial(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_CopyPropertiesFromMaterial_Public_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0002C0F4 File Offset: 0x0002A2F4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 766669, RefRangeEnd = 766690, XrefRangeStart = 766667, XrefRangeEnd = 766669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetShaderKeywords()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetShaderKeywords_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0002C14C File Offset: 0x0002A34C
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 766692, RefRangeEnd = 766709, XrefRangeStart = 766690, XrefRangeEnd = 766692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetShaderKeywords(Il2CppStringArray names)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(names);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetShaderKeywords_Private_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0002C200 File Offset: 0x0002A400
		public unsafe Il2CppStringArray shaderKeywords
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 766669, RefRangeEnd = 766690, XrefRangeStart = 766669, XrefRangeEnd = 766690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_get_shaderKeywords_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 766692, RefRangeEnd = 766709, XrefRangeStart = 766692, XrefRangeEnd = 766709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_set_shaderKeywords_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0002C25C File Offset: 0x0002A45C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 766711, RefRangeEnd = 766713, XrefRangeStart = 766709, XrefRangeEnd = 766711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ComputeCRC()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_ComputeCRC_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0002C2AC File Offset: 0x0002A4AC
		[CallerCount(122)]
		[CachedScanResults(RefRangeStart = 766715, RefRangeEnd = 766837, XrefRangeStart = 766713, XrefRangeEnd = 766715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloatImpl(int name, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetFloatImpl_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0002C314 File Offset: 0x0002A514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766837, XrefRangeEnd = 766839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColorImpl(int name, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetColorImpl_Private_Void_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0002C37C File Offset: 0x0002A57C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766839, XrefRangeEnd = 766841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixImpl(int name, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrixImpl_Private_Void_Int32_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0002C3E4 File Offset: 0x0002A5E4
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 766843, RefRangeEnd = 766890, XrefRangeStart = 766841, XrefRangeEnd = 766843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureImpl(int name, Texture value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureImpl_Private_Void_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0002C450 File Offset: 0x0002A650
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 766892, RefRangeEnd = 766895, XrefRangeStart = 766890, XrefRangeEnd = 766892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGraphicsBufferImpl(int name, GraphicsBuffer value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetGraphicsBufferImpl_Private_Void_Int32_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0002C4BC File Offset: 0x0002A6BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 766897, RefRangeEnd = 766898, XrefRangeStart = 766895, XrefRangeEnd = 766897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetConstantBufferImpl_Private_Void_Int32_ComputeBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0002C550 File Offset: 0x0002A750
		[CallerCount(97)]
		[CachedScanResults(RefRangeStart = 766900, RefRangeEnd = 766997, XrefRangeStart = 766898, XrefRangeEnd = 766900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetFloatImpl(int name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetFloatImpl_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0002C5B4 File Offset: 0x0002A7B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 766997, XrefRangeEnd = 766999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color GetColorImpl(int name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetColorImpl_Private_Color_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002C618 File Offset: 0x0002A818
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 767001, RefRangeEnd = 767021, XrefRangeStart = 766999, XrefRangeEnd = 767001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture GetTextureImpl(int name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureImpl_Private_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0002C680 File Offset: 0x0002A880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767021, XrefRangeEnd = 767023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArrayImpl(int name, Il2CppStructArray<Vector4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetVectorArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0002C700 File Offset: 0x0002A900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767023, XrefRangeEnd = 767025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArrayImpl(int name, Il2CppStructArray<Matrix4x4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrixArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0002C780 File Offset: 0x0002A980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767025, XrefRangeEnd = 767027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector4 GetTextureScaleAndOffsetImpl(int name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureScaleAndOffsetImpl_Private_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0002C7E4 File Offset: 0x0002A9E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 767029, RefRangeEnd = 767033, XrefRangeStart = 767027, XrefRangeEnd = 767029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureOffsetImpl(int name, Vector2 offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureOffsetImpl_Private_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0002C84C File Offset: 0x0002AA4C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 767035, RefRangeEnd = 767039, XrefRangeStart = 767033, XrefRangeEnd = 767035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureScaleImpl(int name, Vector2 scale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureScaleImpl_Private_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0002C8B4 File Offset: 0x0002AAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767039, XrefRangeEnd = 767062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArray(int name, Il2CppStructArray<Vector4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetVectorArray_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0002C934 File Offset: 0x0002AB34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 767085, RefRangeEnd = 767087, XrefRangeStart = 767062, XrefRangeEnd = 767085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArray(int name, Il2CppStructArray<Matrix4x4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrixArray_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0002C9B4 File Offset: 0x0002ABB4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 767091, RefRangeEnd = 767096, XrefRangeStart = 767087, XrefRangeEnd = 767091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(string name, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x0002CA20 File Offset: 0x0002AC20
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 767098, RefRangeEnd = 767118, XrefRangeStart = 767096, XrefRangeEnd = 767098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(int nameID, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0002CA88 File Offset: 0x0002AC88
		[CallerCount(212)]
		[CachedScanResults(RefRangeStart = 767122, RefRangeEnd = 767334, XrefRangeStart = 767118, XrefRangeEnd = 767122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(string name, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0002CAF4 File Offset: 0x0002ACF4
		[CallerCount(122)]
		[CachedScanResults(RefRangeStart = 766715, RefRangeEnd = 766837, XrefRangeStart = 766715, XrefRangeEnd = 766837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(int nameID, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0002CB5C File Offset: 0x0002AD5C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 767338, RefRangeEnd = 767372, XrefRangeStart = 767334, XrefRangeEnd = 767338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColor(string name, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetColor_Public_Void_String_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0002CBC8 File Offset: 0x0002ADC8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 767374, RefRangeEnd = 767380, XrefRangeStart = 767372, XrefRangeEnd = 767374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColor(int nameID, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetColor_Public_Void_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0002CC30 File Offset: 0x0002AE30
		[CallerCount(63)]
		[CachedScanResults(RefRangeStart = 767382, RefRangeEnd = 767445, XrefRangeStart = 767380, XrefRangeEnd = 767382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector(int nameID, Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0002CC98 File Offset: 0x0002AE98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 767449, RefRangeEnd = 767452, XrefRangeStart = 767445, XrefRangeEnd = 767449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrix(string name, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrix_Public_Void_String_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0002CD04 File Offset: 0x0002AF04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 767454, RefRangeEnd = 767457, XrefRangeStart = 767452, XrefRangeEnd = 767454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrix(int nameID, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrix_Public_Void_Int32_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0002CD6C File Offset: 0x0002AF6C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 767461, RefRangeEnd = 767473, XrefRangeStart = 767457, XrefRangeEnd = 767461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(string name, Texture value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0002CDE0 File Offset: 0x0002AFE0
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 766843, RefRangeEnd = 766890, XrefRangeStart = 766843, XrefRangeEnd = 766890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(int nameID, Texture value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0002CE4C File Offset: 0x0002B04C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 766892, RefRangeEnd = 766895, XrefRangeStart = 766892, XrefRangeEnd = 766895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBuffer(int nameID, GraphicsBuffer value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0002CEB8 File Offset: 0x0002B0B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 766897, RefRangeEnd = 766898, XrefRangeStart = 766897, XrefRangeEnd = 766898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetConstantBuffer_Public_Void_Int32_ComputeBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0002CF4C File Offset: 0x0002B14C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 767483, RefRangeEnd = 767487, XrefRangeStart = 767473, XrefRangeEnd = 767483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArray(int nameID, Il2CppStructArray<Vector4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0002CFB8 File Offset: 0x0002B1B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 767490, RefRangeEnd = 767492, XrefRangeStart = 767487, XrefRangeEnd = 767490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArray(string name, Il2CppStructArray<Matrix4x4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrixArray_Public_Void_String_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0002D02C File Offset: 0x0002B22C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 767493, RefRangeEnd = 767496, XrefRangeStart = 767492, XrefRangeEnd = 767493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArray(int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrixArray_Public_Void_Int32_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0002D098 File Offset: 0x0002B298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767500, RefRangeEnd = 767501, XrefRangeStart = 767496, XrefRangeEnd = 767500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInt(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetInt_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0002D100 File Offset: 0x0002B300
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 767505, RefRangeEnd = 767507, XrefRangeStart = 767501, XrefRangeEnd = 767505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetFloat(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetFloat_Public_Single_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0002D168 File Offset: 0x0002B368
		[CallerCount(97)]
		[CachedScanResults(RefRangeStart = 766900, RefRangeEnd = 766997, XrefRangeStart = 766900, XrefRangeEnd = 766997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetFloat(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0002D1CC File Offset: 0x0002B3CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767511, RefRangeEnd = 767512, XrefRangeStart = 767507, XrefRangeEnd = 767511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color GetColor(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetColor_Public_Color_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0002D234 File Offset: 0x0002B434
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 767514, RefRangeEnd = 767518, XrefRangeStart = 767512, XrefRangeEnd = 767514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color GetColor(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetColor_Public_Color_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0002D298 File Offset: 0x0002B498
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 767520, RefRangeEnd = 767522, XrefRangeStart = 767518, XrefRangeEnd = 767520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector4 GetVector(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetVector_Public_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0002D2FC File Offset: 0x0002B4FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 767526, RefRangeEnd = 767529, XrefRangeStart = 767522, XrefRangeEnd = 767526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture GetTexture(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTexture_Public_Texture_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0002D36C File Offset: 0x0002B56C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 767001, RefRangeEnd = 767021, XrefRangeStart = 767001, XrefRangeEnd = 767021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture GetTexture(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTexture_Public_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0002D3D4 File Offset: 0x0002B5D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767533, RefRangeEnd = 767534, XrefRangeStart = 767529, XrefRangeEnd = 767533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureOffset(string name, Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureOffset_Public_Void_String_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0002D440 File Offset: 0x0002B640
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 767029, RefRangeEnd = 767033, XrefRangeStart = 767029, XrefRangeEnd = 767033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureOffset(int nameID, Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureOffset_Public_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0002D4A8 File Offset: 0x0002B6A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767538, RefRangeEnd = 767539, XrefRangeStart = 767534, XrefRangeEnd = 767538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureScale(string name, Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureScale_Public_Void_String_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0002D514 File Offset: 0x0002B714
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 767035, RefRangeEnd = 767039, XrefRangeStart = 767035, XrefRangeEnd = 767039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureScale(int nameID, Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureScale_Public_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0002D57C File Offset: 0x0002B77C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767543, RefRangeEnd = 767544, XrefRangeStart = 767539, XrefRangeEnd = 767543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTextureOffset(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureOffset_Public_Vector2_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0002D5E4 File Offset: 0x0002B7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767544, XrefRangeEnd = 767546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTextureOffset(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureOffset_Public_Vector2_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0002D648 File Offset: 0x0002B848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767550, RefRangeEnd = 767551, XrefRangeStart = 767546, XrefRangeEnd = 767550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTextureScale(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureScale_Public_Vector2_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0002D6B0 File Offset: 0x0002B8B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767551, XrefRangeEnd = 767553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTextureScale(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureScale_Public_Vector2_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0002D714 File Offset: 0x0002B914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767553, XrefRangeEnd = 767555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColorImpl_Injected(int name, ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetColorImpl_Injected_Private_Void_Int32_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0002D77C File Offset: 0x0002B97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767555, XrefRangeEnd = 767557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixImpl_Injected(int name, ref Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetMatrixImpl_Injected_Private_Void_Int32_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0002D7E4 File Offset: 0x0002B9E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767557, XrefRangeEnd = 767559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetColorImpl_Injected(int name, out Color ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetColorImpl_Injected_Private_Void_Int32_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0002D84C File Offset: 0x0002BA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767559, XrefRangeEnd = 767561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTextureScaleAndOffsetImpl_Injected(int name, out Vector4 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_GetTextureScaleAndOffsetImpl_Injected_Private_Void_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0002D8B4 File Offset: 0x0002BAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767561, XrefRangeEnd = 767563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureOffsetImpl_Injected(int name, ref Vector2 offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureOffsetImpl_Injected_Private_Void_Int32_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0002D91C File Offset: 0x0002BB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767563, XrefRangeEnd = 767565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureScaleImpl_Injected(int name, ref Vector2 scale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Material.NativeMethodInfoPtr_SetTextureScaleImpl_Injected_Private_Void_Int32_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0002D984 File Offset: 0x0002BB84
		// Note: this type is marked as 'beforefieldinit'.
		static Material()
		{
			Il2CppClassPointerStore<Material>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Material");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Material>.NativeClassPtr);
			Material.NativeMethodInfoPtr_CreateWithShader_Private_Static_Void_Material_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664194);
			Material.NativeMethodInfoPtr_CreateWithMaterial_Private_Static_Void_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664195);
			Material.NativeMethodInfoPtr_CreateWithString_Private_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664196);
			Material.NativeMethodInfoPtr__ctor_Public_Void_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664197);
			Material.NativeMethodInfoPtr__ctor_Public_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664198);
			Material.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664199);
			Material.NativeMethodInfoPtr_get_shader_Public_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664200);
			Material.NativeMethodInfoPtr_set_shader_Public_set_Void_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664201);
			Material.NativeMethodInfoPtr_get_color_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664202);
			Material.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664203);
			Material.NativeMethodInfoPtr_get_mainTexture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664204);
			Material.NativeMethodInfoPtr_set_mainTexture_Public_set_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664205);
			Material.NativeMethodInfoPtr_get_mainTextureOffset_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664206);
			Material.NativeMethodInfoPtr_set_mainTextureOffset_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664207);
			Material.NativeMethodInfoPtr_get_mainTextureScale_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664208);
			Material.NativeMethodInfoPtr_set_mainTextureScale_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664209);
			Material.NativeMethodInfoPtr_GetFirstPropertyNameIdByAttribute_Private_Int32_ShaderPropertyFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664210);
			Material.NativeMethodInfoPtr_HasProperty_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664211);
			Material.NativeMethodInfoPtr_HasProperty_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664212);
			Material.NativeMethodInfoPtr_set_renderQueue_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664213);
			Material.NativeMethodInfoPtr_get_rawRenderQueue_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664214);
			Material.NativeMethodInfoPtr_EnableKeyword_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664215);
			Material.NativeMethodInfoPtr_DisableKeyword_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664216);
			Material.NativeMethodInfoPtr_get_enableInstancing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664217);
			Material.NativeMethodInfoPtr_set_enableInstancing_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664218);
			Material.NativeMethodInfoPtr_get_passCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664219);
			Material.NativeMethodInfoPtr_FindPass_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664220);
			Material.NativeMethodInfoPtr_GetTagImpl_Private_String_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664221);
			Material.NativeMethodInfoPtr_GetTag_Public_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664222);
			Material.NativeMethodInfoPtr_SetPass_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664223);
			Material.NativeMethodInfoPtr_CopyPropertiesFromMaterial_Public_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664224);
			Material.NativeMethodInfoPtr_GetShaderKeywords_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664225);
			Material.NativeMethodInfoPtr_SetShaderKeywords_Private_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664226);
			Material.NativeMethodInfoPtr_get_shaderKeywords_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664227);
			Material.NativeMethodInfoPtr_set_shaderKeywords_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664228);
			Material.NativeMethodInfoPtr_ComputeCRC_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664229);
			Material.NativeMethodInfoPtr_SetFloatImpl_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664230);
			Material.NativeMethodInfoPtr_SetColorImpl_Private_Void_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664231);
			Material.NativeMethodInfoPtr_SetMatrixImpl_Private_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664232);
			Material.NativeMethodInfoPtr_SetTextureImpl_Private_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664233);
			Material.NativeMethodInfoPtr_SetGraphicsBufferImpl_Private_Void_Int32_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664234);
			Material.NativeMethodInfoPtr_SetConstantBufferImpl_Private_Void_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664235);
			Material.NativeMethodInfoPtr_GetFloatImpl_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664236);
			Material.NativeMethodInfoPtr_GetColorImpl_Private_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664237);
			Material.NativeMethodInfoPtr_GetTextureImpl_Private_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664238);
			Material.NativeMethodInfoPtr_SetVectorArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664239);
			Material.NativeMethodInfoPtr_SetMatrixArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664240);
			Material.NativeMethodInfoPtr_GetTextureScaleAndOffsetImpl_Private_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664241);
			Material.NativeMethodInfoPtr_SetTextureOffsetImpl_Private_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664242);
			Material.NativeMethodInfoPtr_SetTextureScaleImpl_Private_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664243);
			Material.NativeMethodInfoPtr_SetVectorArray_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664244);
			Material.NativeMethodInfoPtr_SetMatrixArray_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664245);
			Material.NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664246);
			Material.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664247);
			Material.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664248);
			Material.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664249);
			Material.NativeMethodInfoPtr_SetColor_Public_Void_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664250);
			Material.NativeMethodInfoPtr_SetColor_Public_Void_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664251);
			Material.NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664252);
			Material.NativeMethodInfoPtr_SetMatrix_Public_Void_String_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664253);
			Material.NativeMethodInfoPtr_SetMatrix_Public_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664254);
			Material.NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664255);
			Material.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664256);
			Material.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664257);
			Material.NativeMethodInfoPtr_SetConstantBuffer_Public_Void_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664258);
			Material.NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664259);
			Material.NativeMethodInfoPtr_SetMatrixArray_Public_Void_String_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664260);
			Material.NativeMethodInfoPtr_SetMatrixArray_Public_Void_Int32_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664261);
			Material.NativeMethodInfoPtr_GetInt_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664262);
			Material.NativeMethodInfoPtr_GetFloat_Public_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664263);
			Material.NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664264);
			Material.NativeMethodInfoPtr_GetColor_Public_Color_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664265);
			Material.NativeMethodInfoPtr_GetColor_Public_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664266);
			Material.NativeMethodInfoPtr_GetVector_Public_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664267);
			Material.NativeMethodInfoPtr_GetTexture_Public_Texture_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664268);
			Material.NativeMethodInfoPtr_GetTexture_Public_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664269);
			Material.NativeMethodInfoPtr_SetTextureOffset_Public_Void_String_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664270);
			Material.NativeMethodInfoPtr_SetTextureOffset_Public_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664271);
			Material.NativeMethodInfoPtr_SetTextureScale_Public_Void_String_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664272);
			Material.NativeMethodInfoPtr_SetTextureScale_Public_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664273);
			Material.NativeMethodInfoPtr_GetTextureOffset_Public_Vector2_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664274);
			Material.NativeMethodInfoPtr_GetTextureOffset_Public_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664275);
			Material.NativeMethodInfoPtr_GetTextureScale_Public_Vector2_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664276);
			Material.NativeMethodInfoPtr_GetTextureScale_Public_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664277);
			Material.NativeMethodInfoPtr_SetColorImpl_Injected_Private_Void_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664278);
			Material.NativeMethodInfoPtr_SetMatrixImpl_Injected_Private_Void_Int32_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664279);
			Material.NativeMethodInfoPtr_GetColorImpl_Injected_Private_Void_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664280);
			Material.NativeMethodInfoPtr_GetTextureScaleAndOffsetImpl_Injected_Private_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664281);
			Material.NativeMethodInfoPtr_SetTextureOffsetImpl_Injected_Private_Void_Int32_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664282);
			Material.NativeMethodInfoPtr_SetTextureScaleImpl_Injected_Private_Void_Int32_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Material>.NativeClassPtr, 100664283);
			Material.GetDefaultMaterialDelegateField = IL2CPP.ResolveICall<Material.GetDefaultMaterialDelegate>("UnityEngine.Material::GetDefaultMaterial");
			Material.GetDefaultParticleMaterialDelegateField = IL2CPP.ResolveICall<Material.GetDefaultParticleMaterialDelegate>("UnityEngine.Material::GetDefaultParticleMaterial");
			Material.GetDefaultLineMaterialDelegateField = IL2CPP.ResolveICall<Material.GetDefaultLineMaterialDelegate>("UnityEngine.Material::GetDefaultLineMaterial");
			Material.HasFloatImplDelegateField = IL2CPP.ResolveICall<Material.HasFloatImplDelegate>("UnityEngine.Material::HasFloatImpl");
			Material.HasIntImplDelegateField = IL2CPP.ResolveICall<Material.HasIntImplDelegate>("UnityEngine.Material::HasIntImpl");
			Material.HasTextureImplDelegateField = IL2CPP.ResolveICall<Material.HasTextureImplDelegate>("UnityEngine.Material::HasTextureImpl");
			Material.HasMatrixImplDelegateField = IL2CPP.ResolveICall<Material.HasMatrixImplDelegate>("UnityEngine.Material::HasMatrixImpl");
			Material.HasVectorImplDelegateField = IL2CPP.ResolveICall<Material.HasVectorImplDelegate>("UnityEngine.Material::HasVectorImpl");
			Material.HasBufferImplDelegateField = IL2CPP.ResolveICall<Material.HasBufferImplDelegate>("UnityEngine.Material::HasBufferImpl");
			Material.HasConstantBufferImplDelegateField = IL2CPP.ResolveICall<Material.HasConstantBufferImplDelegate>("UnityEngine.Material::HasConstantBufferImpl");
			Material.get_renderQueueDelegateField = IL2CPP.ResolveICall<Material.get_renderQueueDelegate>("UnityEngine.Material::get_renderQueue");
			Material.IsKeywordEnabledDelegateField = IL2CPP.ResolveICall<Material.IsKeywordEnabledDelegate>("UnityEngine.Material::IsKeywordEnabled");
			Material.get_globalIlluminationFlagsDelegateField = IL2CPP.ResolveICall<Material.get_globalIlluminationFlagsDelegate>("UnityEngine.Material::get_globalIlluminationFlags");
			Material.set_globalIlluminationFlagsDelegateField = IL2CPP.ResolveICall<Material.set_globalIlluminationFlagsDelegate>("UnityEngine.Material::set_globalIlluminationFlags");
			Material.get_doubleSidedGIDelegateField = IL2CPP.ResolveICall<Material.get_doubleSidedGIDelegate>("UnityEngine.Material::get_doubleSidedGI");
			Material.set_doubleSidedGIDelegateField = IL2CPP.ResolveICall<Material.set_doubleSidedGIDelegate>("UnityEngine.Material::set_doubleSidedGI");
			Material.SetShaderPassEnabledDelegateField = IL2CPP.ResolveICall<Material.SetShaderPassEnabledDelegate>("UnityEngine.Material::SetShaderPassEnabled");
			Material.GetShaderPassEnabledDelegateField = IL2CPP.ResolveICall<Material.GetShaderPassEnabledDelegate>("UnityEngine.Material::GetShaderPassEnabled");
			Material.GetPassNameDelegateField = IL2CPP.ResolveICall<Material.GetPassNameDelegate>("UnityEngine.Material::GetPassName");
			Material.SetOverrideTagDelegateField = IL2CPP.ResolveICall<Material.SetOverrideTagDelegate>("UnityEngine.Material::SetOverrideTag");
			Material.LerpDelegateField = IL2CPP.ResolveICall<Material.LerpDelegate>("UnityEngine.Material::Lerp");
			Material.CopyMatchingPropertiesFromMaterialDelegateField = IL2CPP.ResolveICall<Material.CopyMatchingPropertiesFromMaterialDelegate>("UnityEngine.Material::CopyMatchingPropertiesFromMaterial");
			Material.GetTexturePropertyNamesDelegateField = IL2CPP.ResolveICall<Material.GetTexturePropertyNamesDelegate>("UnityEngine.Material::GetTexturePropertyNames");
			Material.GetTexturePropertyNameIDsDelegateField = IL2CPP.ResolveICall<Material.GetTexturePropertyNameIDsDelegate>("UnityEngine.Material::GetTexturePropertyNameIDs");
			Material.GetTexturePropertyNamesInternalDelegateField = IL2CPP.ResolveICall<Material.GetTexturePropertyNamesInternalDelegate>("UnityEngine.Material::GetTexturePropertyNamesInternal");
			Material.GetTexturePropertyNameIDsInternalDelegateField = IL2CPP.ResolveICall<Material.GetTexturePropertyNameIDsInternalDelegate>("UnityEngine.Material::GetTexturePropertyNameIDsInternal");
			Material.SetIntImplDelegateField = IL2CPP.ResolveICall<Material.SetIntImplDelegate>("UnityEngine.Material::SetIntImpl");
			Material.SetRenderTextureImplDelegateField = IL2CPP.ResolveICall<Material.SetRenderTextureImplDelegate>("UnityEngine.Material::SetRenderTextureImpl");
			Material.SetBufferImplDelegateField = IL2CPP.ResolveICall<Material.SetBufferImplDelegate>("UnityEngine.Material::SetBufferImpl");
			Material.SetConstantGraphicsBufferImplDelegateField = IL2CPP.ResolveICall<Material.SetConstantGraphicsBufferImplDelegate>("UnityEngine.Material::SetConstantGraphicsBufferImpl");
			Material.GetIntImplDelegateField = IL2CPP.ResolveICall<Material.GetIntImplDelegate>("UnityEngine.Material::GetIntImpl");
			Material.SetFloatArrayImplDelegateField = IL2CPP.ResolveICall<Material.SetFloatArrayImplDelegate>("UnityEngine.Material::SetFloatArrayImpl");
			Material.SetColorArrayImplDelegateField = IL2CPP.ResolveICall<Material.SetColorArrayImplDelegate>("UnityEngine.Material::SetColorArrayImpl");
			Material.GetFloatArrayImplDelegateField = IL2CPP.ResolveICall<Material.GetFloatArrayImplDelegate>("UnityEngine.Material::GetFloatArrayImpl");
			Material.GetVectorArrayImplDelegateField = IL2CPP.ResolveICall<Material.GetVectorArrayImplDelegate>("UnityEngine.Material::GetVectorArrayImpl");
			Material.GetColorArrayImplDelegateField = IL2CPP.ResolveICall<Material.GetColorArrayImplDelegate>("UnityEngine.Material::GetColorArrayImpl");
			Material.GetMatrixArrayImplDelegateField = IL2CPP.ResolveICall<Material.GetMatrixArrayImplDelegate>("UnityEngine.Material::GetMatrixArrayImpl");
			Material.GetFloatArrayCountImplDelegateField = IL2CPP.ResolveICall<Material.GetFloatArrayCountImplDelegate>("UnityEngine.Material::GetFloatArrayCountImpl");
			Material.GetVectorArrayCountImplDelegateField = IL2CPP.ResolveICall<Material.GetVectorArrayCountImplDelegate>("UnityEngine.Material::GetVectorArrayCountImpl");
			Material.GetColorArrayCountImplDelegateField = IL2CPP.ResolveICall<Material.GetColorArrayCountImplDelegate>("UnityEngine.Material::GetColorArrayCountImpl");
			Material.GetMatrixArrayCountImplDelegateField = IL2CPP.ResolveICall<Material.GetMatrixArrayCountImplDelegate>("UnityEngine.Material::GetMatrixArrayCountImpl");
			Material.ExtractFloatArrayImplDelegateField = IL2CPP.ResolveICall<Material.ExtractFloatArrayImplDelegate>("UnityEngine.Material::ExtractFloatArrayImpl");
			Material.ExtractVectorArrayImplDelegateField = IL2CPP.ResolveICall<Material.ExtractVectorArrayImplDelegate>("UnityEngine.Material::ExtractVectorArrayImpl");
			Material.ExtractColorArrayImplDelegateField = IL2CPP.ResolveICall<Material.ExtractColorArrayImplDelegate>("UnityEngine.Material::ExtractColorArrayImpl");
			Material.ExtractMatrixArrayImplDelegateField = IL2CPP.ResolveICall<Material.ExtractMatrixArrayImplDelegate>("UnityEngine.Material::ExtractMatrixArrayImpl");
			Material.GetMatrixImpl_InjectedDelegateField = IL2CPP.ResolveICall<Material.GetMatrixImpl_InjectedDelegate>("UnityEngine.Material::GetMatrixImpl_Injected");
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public Material(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0002E370 File Offset: 0x0002C570
		public static Material Create(string scriptContents)
		{
			return new Material(scriptContents);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0002E388 File Offset: 0x0002C588
		public static Material GetDefaultMaterial()
		{
			IntPtr intPtr = Material.GetDefaultMaterialDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0002E3B8 File Offset: 0x0002C5B8
		public static Material GetDefaultParticleMaterial()
		{
			IntPtr intPtr = Material.GetDefaultParticleMaterialDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0002E3E8 File Offset: 0x0002C5E8
		public static Material GetDefaultLineMaterial()
		{
			IntPtr intPtr = Material.GetDefaultLineMaterialDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x0002E417 File Offset: 0x0002C617
		public bool HasFloatImpl(int name)
		{
			return Material.HasFloatImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x0002E430 File Offset: 0x0002C630
		public bool HasFloat(string name)
		{
			return this.HasFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0002E450 File Offset: 0x0002C650
		public bool HasFloat(int nameID)
		{
			return this.HasFloatImpl(nameID);
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x0002E46C File Offset: 0x0002C66C
		public bool HasInt(string name)
		{
			return this.HasFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0002E48C File Offset: 0x0002C68C
		public bool HasInt(int nameID)
		{
			return this.HasFloatImpl(nameID);
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0002E4A5 File Offset: 0x0002C6A5
		public bool HasIntImpl(int name)
		{
			return Material.HasIntImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0002E4BC File Offset: 0x0002C6BC
		public bool HasInteger(string name)
		{
			return this.HasIntImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0002E4DC File Offset: 0x0002C6DC
		public bool HasInteger(int nameID)
		{
			return this.HasIntImpl(nameID);
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0002E4F5 File Offset: 0x0002C6F5
		public bool HasTextureImpl(int name)
		{
			return Material.HasTextureImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0002E50C File Offset: 0x0002C70C
		public bool HasTexture(string name)
		{
			return this.HasTextureImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0002E52C File Offset: 0x0002C72C
		public bool HasTexture(int nameID)
		{
			return this.HasTextureImpl(nameID);
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0002E545 File Offset: 0x0002C745
		public bool HasMatrixImpl(int name)
		{
			return Material.HasMatrixImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0002E55C File Offset: 0x0002C75C
		public bool HasMatrix(string name)
		{
			return this.HasMatrixImpl(Shader.PropertyToID(name));
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0002E57C File Offset: 0x0002C77C
		public bool HasMatrix(int nameID)
		{
			return this.HasMatrixImpl(nameID);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0002E595 File Offset: 0x0002C795
		public bool HasVectorImpl(int name)
		{
			return Material.HasVectorImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0002E5AC File Offset: 0x0002C7AC
		public bool HasVector(string name)
		{
			return this.HasVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0002E5CC File Offset: 0x0002C7CC
		public bool HasVector(int nameID)
		{
			return this.HasVectorImpl(nameID);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0002E5E8 File Offset: 0x0002C7E8
		public bool HasColor(string name)
		{
			return this.HasVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0002E608 File Offset: 0x0002C808
		public bool HasColor(int nameID)
		{
			return this.HasVectorImpl(nameID);
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0002E621 File Offset: 0x0002C821
		public bool HasBufferImpl(int name)
		{
			return Material.HasBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0002E638 File Offset: 0x0002C838
		public bool HasBuffer(string name)
		{
			return this.HasBufferImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0002E658 File Offset: 0x0002C858
		public bool HasBuffer(int nameID)
		{
			return this.HasBufferImpl(nameID);
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0002E671 File Offset: 0x0002C871
		public bool HasConstantBufferImpl(int name)
		{
			return Material.HasConstantBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0002E688 File Offset: 0x0002C888
		public bool HasConstantBuffer(string name)
		{
			return this.HasConstantBufferImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x0002E6A8 File Offset: 0x0002C8A8
		public bool HasConstantBuffer(int nameID)
		{
			return this.HasConstantBufferImpl(nameID);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0002E6D3 File Offset: 0x0002C8D3
		public bool IsKeywordEnabled(string keyword)
		{
			return Material.IsKeywordEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(keyword));
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0002E6EE File Offset: 0x0002C8EE
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x0002E700 File Offset: 0x0002C900
		public MaterialGlobalIlluminationFlags globalIlluminationFlags
		{
			get
			{
				return Material.get_globalIlluminationFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Material.set_globalIlluminationFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0002E716 File Offset: 0x0002C916
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x0002E728 File Offset: 0x0002C928
		public bool doubleSidedGI
		{
			get
			{
				return Material.get_doubleSidedGIDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Material.set_doubleSidedGIDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0002E73E File Offset: 0x0002C93E
		public void SetShaderPassEnabled(string passName, bool enabled)
		{
			Material.SetShaderPassEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(passName), enabled);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0002E75D File Offset: 0x0002C95D
		public bool GetShaderPassEnabled(string passName)
		{
			return Material.GetShaderPassEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(passName));
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0002E778 File Offset: 0x0002C978
		public string GetPassName(int pass)
		{
			IntPtr intPtr = Material.GetPassNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), pass);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0002E7A6 File Offset: 0x0002C9A6
		public void SetOverrideTag(string tag, string val)
		{
			Material.SetOverrideTagDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(tag), IL2CPP.ManagedStringToIl2Cpp(val));
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0002E7CC File Offset: 0x0002C9CC
		public string GetTag(string tag, bool searchFallbacks, string defaultValue)
		{
			return this.GetTagImpl(tag, !searchFallbacks, defaultValue);
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0002E7EA File Offset: 0x0002C9EA
		public void Lerp(Material start, Material end, float t)
		{
			Material.LerpDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(start), IL2CPP.Il2CppObjectBaseToPtr(end), t);
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0002E812 File Offset: 0x0002CA12
		public void CopyMatchingPropertiesFromMaterial(Material mat)
		{
			Material.CopyMatchingPropertiesFromMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mat));
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x0002E830 File Offset: 0x0002CA30
		public Il2CppStringArray GetTexturePropertyNames()
		{
			IntPtr intPtr = Material.GetTexturePropertyNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0002E868 File Offset: 0x0002CA68
		public Il2CppStructArray<int> GetTexturePropertyNameIDs()
		{
			IntPtr intPtr = Material.GetTexturePropertyNameIDsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0002E89D File Offset: 0x0002CA9D
		public void GetTexturePropertyNamesInternal(Object outNames)
		{
			Material.GetTexturePropertyNamesInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(outNames));
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0002E8B8 File Offset: 0x0002CAB8
		public void GetTexturePropertyNameIDsInternal(Object outNames)
		{
			Material.GetTexturePropertyNameIDsInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(outNames));
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x0002E8D4 File Offset: 0x0002CAD4
		public void GetTexturePropertyNames(List<string> outNames)
		{
			bool flag = outNames == null;
			if (flag)
			{
				throw new ArgumentNullException("outNames");
			}
			this.GetTexturePropertyNamesInternal(outNames);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x0002E900 File Offset: 0x0002CB00
		public void GetTexturePropertyNameIDs(List<int> outNames)
		{
			bool flag = outNames == null;
			if (flag)
			{
				throw new ArgumentNullException("outNames");
			}
			this.GetTexturePropertyNameIDsInternal(outNames);
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0002E92A File Offset: 0x0002CB2A
		public void SetIntImpl(int name, int value)
		{
			Material.SetIntImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, value);
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x0002E944 File Offset: 0x0002CB44
		public void SetRenderTextureImpl(int name, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			Material.SetRenderTextureImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value), element);
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0002E967 File Offset: 0x0002CB67
		public void SetBufferImpl(int name, ComputeBuffer value)
		{
			Material.SetBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0002E986 File Offset: 0x0002CB86
		public void SetConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
		{
			Material.SetConstantGraphicsBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value), offset, size);
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x0002E9AD File Offset: 0x0002CBAD
		public int GetIntImpl(int name)
		{
			return Material.GetIntImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0002E9C4 File Offset: 0x0002CBC4
		public Matrix4x4 GetMatrixImpl(int name)
		{
			Matrix4x4 matrix4x;
			this.GetMatrixImpl_Injected(name, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0002E9DB File Offset: 0x0002CBDB
		public void SetFloatArrayImpl(int name, Il2CppStructArray<float> values, int count)
		{
			Material.SetFloatArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(values), count);
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0002E9FE File Offset: 0x0002CBFE
		public void SetColorArrayImpl(int name, Il2CppStructArray<Color> values, int count)
		{
			Material.SetColorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(values), count);
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0002EA24 File Offset: 0x0002CC24
		public Il2CppStructArray<float> GetFloatArrayImpl(int name)
		{
			IntPtr intPtr = Material.GetFloatArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0002EA60 File Offset: 0x0002CC60
		public Il2CppStructArray<Vector4> GetVectorArrayImpl(int name)
		{
			IntPtr intPtr = Material.GetVectorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0002EA9C File Offset: 0x0002CC9C
		public Il2CppStructArray<Color> GetColorArrayImpl(int name)
		{
			IntPtr intPtr = Material.GetColorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0002EAD8 File Offset: 0x0002CCD8
		public Il2CppStructArray<Matrix4x4> GetMatrixArrayImpl(int name)
		{
			IntPtr intPtr = Material.GetMatrixArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0002EB11 File Offset: 0x0002CD11
		public int GetFloatArrayCountImpl(int name)
		{
			return Material.GetFloatArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x0002EB27 File Offset: 0x0002CD27
		public int GetVectorArrayCountImpl(int name)
		{
			return Material.GetVectorArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x0002EB3D File Offset: 0x0002CD3D
		public int GetColorArrayCountImpl(int name)
		{
			return Material.GetColorArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0002EB53 File Offset: 0x0002CD53
		public int GetMatrixArrayCountImpl(int name)
		{
			return Material.GetMatrixArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0002EB69 File Offset: 0x0002CD69
		public void ExtractFloatArrayImpl(int name, [Out] Il2CppStructArray<float> val)
		{
			Material.ExtractFloatArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0002EB88 File Offset: 0x0002CD88
		public void ExtractVectorArrayImpl(int name, [Out] Il2CppStructArray<Vector4> val)
		{
			Material.ExtractVectorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0002EBA7 File Offset: 0x0002CDA7
		public void ExtractColorArrayImpl(int name, [Out] Il2CppStructArray<Color> val)
		{
			Material.ExtractColorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0002EBC6 File Offset: 0x0002CDC6
		public void ExtractMatrixArrayImpl(int name, [Out] Il2CppStructArray<Matrix4x4> val)
		{
			Material.ExtractMatrixArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0002EBE8 File Offset: 0x0002CDE8
		public void SetFloatArray(int name, Il2CppStructArray<float> values, int count)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			bool flag3 = values.Length < count;
			if (flag3)
			{
				throw new ArgumentException("array has less elements than passed count.");
			}
			this.SetFloatArrayImpl(name, values, count);
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0002EC3C File Offset: 0x0002CE3C
		public void SetColorArray(int name, Il2CppStructArray<Color> values, int count)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			bool flag3 = values.Length < count;
			if (flag3)
			{
				throw new ArgumentException("array has less elements than passed count.");
			}
			this.SetColorArrayImpl(name, values, count);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractFloatArray(int name, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractVectorArray(int name, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractColorArray(int name, List<Color> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractMatrixArray(int name, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0002EC90 File Offset: 0x0002CE90
		public void SetInteger(string name, int value)
		{
			this.SetIntImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0002ECA1 File Offset: 0x0002CEA1
		public void SetInteger(int nameID, int value)
		{
			this.SetIntImpl(nameID, value);
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0002ECAD File Offset: 0x0002CEAD
		public void SetVector(string name, Vector4 value)
		{
			this.SetColorImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0002ECC3 File Offset: 0x0002CEC3
		public void SetTexture(string name, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			this.SetRenderTextureImpl(Shader.PropertyToID(name), value, element);
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0002ECD5 File Offset: 0x0002CED5
		public void SetTexture(int nameID, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			this.SetRenderTextureImpl(nameID, value, element);
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0002ECE2 File Offset: 0x0002CEE2
		public void SetBuffer(string name, ComputeBuffer value)
		{
			this.SetBufferImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0002ECF3 File Offset: 0x0002CEF3
		public void SetBuffer(int nameID, ComputeBuffer value)
		{
			this.SetBufferImpl(nameID, value);
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0002ECFF File Offset: 0x0002CEFF
		public void SetBuffer(string name, GraphicsBuffer value)
		{
			this.SetGraphicsBufferImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0002ED10 File Offset: 0x0002CF10
		public void SetConstantBuffer(string name, ComputeBuffer value, int offset, int size)
		{
			this.SetConstantBufferImpl(Shader.PropertyToID(name), value, offset, size);
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x0002ED24 File Offset: 0x0002CF24
		public void SetConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
		{
			this.SetConstantGraphicsBufferImpl(Shader.PropertyToID(name), value, offset, size);
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0002ED38 File Offset: 0x0002CF38
		public void SetConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
		{
			this.SetConstantGraphicsBufferImpl(nameID, value, offset, size);
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetFloatArray(string name, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetFloatArray(int nameID, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0002ED47 File Offset: 0x0002CF47
		public void SetFloatArray(string name, Il2CppStructArray<float> values)
		{
			this.SetFloatArray(Shader.PropertyToID(name), values, values.Length);
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0002ED5B File Offset: 0x0002CF5B
		public void SetFloatArray(int nameID, Il2CppStructArray<float> values)
		{
			this.SetFloatArray(nameID, values, values.Length);
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetColorArray(string name, List<Color> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetColorArray(int nameID, List<Color> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0002ED6A File Offset: 0x0002CF6A
		public void SetColorArray(string name, Il2CppStructArray<Color> values)
		{
			this.SetColorArray(Shader.PropertyToID(name), values, values.Length);
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0002ED7E File Offset: 0x0002CF7E
		public void SetColorArray(int nameID, Il2CppStructArray<Color> values)
		{
			this.SetColorArray(nameID, values, values.Length);
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetVectorArray(string name, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetVectorArray(int nameID, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0002ED8D File Offset: 0x0002CF8D
		public void SetVectorArray(string name, Il2CppStructArray<Vector4> values)
		{
			this.SetVectorArray(Shader.PropertyToID(name), values, values.Length);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetMatrixArray(string name, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetMatrixArray(int nameID, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0002EDA4 File Offset: 0x0002CFA4
		public int GetInt(int nameID)
		{
			return (int)this.GetFloatImpl(nameID);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0002EDC0 File Offset: 0x0002CFC0
		public int GetInteger(string name)
		{
			return this.GetIntImpl(Shader.PropertyToID(name));
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0002EDE0 File Offset: 0x0002CFE0
		public int GetInteger(int nameID)
		{
			return this.GetIntImpl(nameID);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x0002EDFC File Offset: 0x0002CFFC
		public Vector4 GetVector(string name)
		{
			return this.GetColorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0002EE20 File Offset: 0x0002D020
		public Matrix4x4 GetMatrix(string name)
		{
			return this.GetMatrixImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0002EE40 File Offset: 0x0002D040
		public Matrix4x4 GetMatrix(int nameID)
		{
			return this.GetMatrixImpl(nameID);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0002EE5C File Offset: 0x0002D05C
		public Il2CppStructArray<float> GetFloatArray(string name)
		{
			return this.GetFloatArray(Shader.PropertyToID(name));
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0002EE7C File Offset: 0x0002D07C
		public Il2CppStructArray<float> GetFloatArray(int nameID)
		{
			return (this.GetFloatArrayCountImpl(nameID) != 0) ? this.GetFloatArrayImpl(nameID) : null;
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0002EEA4 File Offset: 0x0002D0A4
		public Il2CppStructArray<Color> GetColorArray(string name)
		{
			return this.GetColorArray(Shader.PropertyToID(name));
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0002EEC4 File Offset: 0x0002D0C4
		public Il2CppStructArray<Color> GetColorArray(int nameID)
		{
			return (this.GetColorArrayCountImpl(nameID) != 0) ? this.GetColorArrayImpl(nameID) : null;
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0002EEEC File Offset: 0x0002D0EC
		public Il2CppStructArray<Vector4> GetVectorArray(string name)
		{
			return this.GetVectorArray(Shader.PropertyToID(name));
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0002EF0C File Offset: 0x0002D10C
		public Il2CppStructArray<Vector4> GetVectorArray(int nameID)
		{
			return (this.GetVectorArrayCountImpl(nameID) != 0) ? this.GetVectorArrayImpl(nameID) : null;
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0002EF34 File Offset: 0x0002D134
		public Il2CppStructArray<Matrix4x4> GetMatrixArray(string name)
		{
			return this.GetMatrixArray(Shader.PropertyToID(name));
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0002EF54 File Offset: 0x0002D154
		public Il2CppStructArray<Matrix4x4> GetMatrixArray(int nameID)
		{
			return (this.GetMatrixArrayCountImpl(nameID) != 0) ? this.GetMatrixArrayImpl(nameID) : null;
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0002EF79 File Offset: 0x0002D179
		public void GetFloatArray(string name, List<float> values)
		{
			this.ExtractFloatArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x0002EF8A File Offset: 0x0002D18A
		public void GetFloatArray(int nameID, List<float> values)
		{
			this.ExtractFloatArray(nameID, values);
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0002EF96 File Offset: 0x0002D196
		public void GetColorArray(string name, List<Color> values)
		{
			this.ExtractColorArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0002EFA7 File Offset: 0x0002D1A7
		public void GetColorArray(int nameID, List<Color> values)
		{
			this.ExtractColorArray(nameID, values);
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0002EFB3 File Offset: 0x0002D1B3
		public void GetVectorArray(string name, List<Vector4> values)
		{
			this.ExtractVectorArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x0002EFC4 File Offset: 0x0002D1C4
		public void GetVectorArray(int nameID, List<Vector4> values)
		{
			this.ExtractVectorArray(nameID, values);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0002EFD0 File Offset: 0x0002D1D0
		public void GetMatrixArray(string name, List<Matrix4x4> values)
		{
			this.ExtractMatrixArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0002EFE1 File Offset: 0x0002D1E1
		public void GetMatrixArray(int nameID, List<Matrix4x4> values)
		{
			this.ExtractMatrixArray(nameID, values);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0002EFED File Offset: 0x0002D1ED
		public void GetMatrixImpl_Injected(int name, out Matrix4x4 ret)
		{
			Material.GetMatrixImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, out ret);
		}

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithShader_Private_Static_Void_Material_Shader_0;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithMaterial_Private_Static_Void_Material_Material_0;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithString_Private_Static_Void_Material_0;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Shader_0;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Material_0;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeMethodInfoPtr_get_shader_Public_get_Shader_0;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeMethodInfoPtr_set_shader_Public_set_Void_Shader_0;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeMethodInfoPtr_get_color_Public_get_Color_0;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_Color_0;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeMethodInfoPtr_get_mainTexture_Public_get_Texture_0;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeMethodInfoPtr_set_mainTexture_Public_set_Void_Texture_0;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeMethodInfoPtr_get_mainTextureOffset_Public_get_Vector2_0;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeMethodInfoPtr_set_mainTextureOffset_Public_set_Void_Vector2_0;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeMethodInfoPtr_get_mainTextureScale_Public_get_Vector2_0;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_set_mainTextureScale_Public_set_Void_Vector2_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstPropertyNameIdByAttribute_Private_Int32_ShaderPropertyFlags_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_HasProperty_Public_Boolean_Int32_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_HasProperty_Public_Boolean_String_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_set_renderQueue_Public_set_Void_Int32_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_get_rawRenderQueue_Internal_get_Int32_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_EnableKeyword_Public_Void_String_0;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_DisableKeyword_Public_Void_String_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_get_enableInstancing_Public_get_Boolean_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_set_enableInstancing_Public_set_Void_Boolean_0;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeMethodInfoPtr_get_passCount_Public_get_Int32_0;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeMethodInfoPtr_FindPass_Public_Int32_String_0;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeMethodInfoPtr_GetTagImpl_Private_String_String_Boolean_String_0;

		// Token: 0x04000844 RID: 2116
		private static readonly IntPtr NativeMethodInfoPtr_GetTag_Public_String_String_Boolean_0;

		// Token: 0x04000845 RID: 2117
		private static readonly IntPtr NativeMethodInfoPtr_SetPass_Public_Boolean_Int32_0;

		// Token: 0x04000846 RID: 2118
		private static readonly IntPtr NativeMethodInfoPtr_CopyPropertiesFromMaterial_Public_Void_Material_0;

		// Token: 0x04000847 RID: 2119
		private static readonly IntPtr NativeMethodInfoPtr_GetShaderKeywords_Private_Il2CppStringArray_0;

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeMethodInfoPtr_SetShaderKeywords_Private_Void_Il2CppStringArray_0;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeMethodInfoPtr_get_shaderKeywords_Public_get_Il2CppStringArray_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeMethodInfoPtr_set_shaderKeywords_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeMethodInfoPtr_ComputeCRC_Public_Int32_0;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_SetFloatImpl_Private_Void_Int32_Single_0;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr_SetColorImpl_Private_Void_Int32_Color_0;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixImpl_Private_Void_Int32_Matrix4x4_0;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureImpl_Private_Void_Int32_Texture_0;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeMethodInfoPtr_SetGraphicsBufferImpl_Private_Void_Int32_GraphicsBuffer_0;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeMethodInfoPtr_SetConstantBufferImpl_Private_Void_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeMethodInfoPtr_GetFloatImpl_Private_Single_Int32_0;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr_GetColorImpl_Private_Color_Int32_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureImpl_Private_Texture_Int32_0;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureScaleAndOffsetImpl_Private_Vector4_Int32_0;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureOffsetImpl_Private_Void_Int32_Vector2_0;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureScaleImpl_Private_Void_Int32_Vector2_0;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArray_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_SetColor_Public_Void_String_Color_0;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeMethodInfoPtr_SetColor_Public_Void_Int32_Color_0;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrix_Public_Void_String_Matrix4x4_0;

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrix_Public_Void_Int32_Matrix4x4_0;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_GraphicsBuffer_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_SetConstantBuffer_Public_Void_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArray_Public_Void_String_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArray_Public_Void_Int32_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeMethodInfoPtr_GetInt_Public_Int32_String_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_GetFloat_Public_Single_String_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr_GetColor_Public_Color_String_0;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr_GetColor_Public_Color_Int32_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_GetVector_Public_Vector4_Int32_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Texture_String_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Texture_Int32_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureOffset_Public_Void_String_Vector2_0;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureOffset_Public_Void_Int32_Vector2_0;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureScale_Public_Void_String_Vector2_0;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureScale_Public_Void_Int32_Vector2_0;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureOffset_Public_Vector2_String_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureOffset_Public_Vector2_Int32_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureScale_Public_Vector2_String_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureScale_Public_Vector2_Int32_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_SetColorImpl_Injected_Private_Void_Int32_byref_Color_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixImpl_Injected_Private_Void_Int32_byref_Matrix4x4_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_GetColorImpl_Injected_Private_Void_Int32_byref_Color_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureScaleAndOffsetImpl_Injected_Private_Void_Int32_byref_Vector4_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureOffsetImpl_Injected_Private_Void_Int32_byref_Vector2_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureScaleImpl_Injected_Private_Void_Int32_byref_Vector2_0;

		// Token: 0x04000882 RID: 2178
		private static readonly Material.GetDefaultMaterialDelegate GetDefaultMaterialDelegateField;

		// Token: 0x04000883 RID: 2179
		private static readonly Material.GetDefaultParticleMaterialDelegate GetDefaultParticleMaterialDelegateField;

		// Token: 0x04000884 RID: 2180
		private static readonly Material.GetDefaultLineMaterialDelegate GetDefaultLineMaterialDelegateField;

		// Token: 0x04000885 RID: 2181
		private static readonly Material.HasFloatImplDelegate HasFloatImplDelegateField;

		// Token: 0x04000886 RID: 2182
		private static readonly Material.HasIntImplDelegate HasIntImplDelegateField;

		// Token: 0x04000887 RID: 2183
		private static readonly Material.HasTextureImplDelegate HasTextureImplDelegateField;

		// Token: 0x04000888 RID: 2184
		private static readonly Material.HasMatrixImplDelegate HasMatrixImplDelegateField;

		// Token: 0x04000889 RID: 2185
		private static readonly Material.HasVectorImplDelegate HasVectorImplDelegateField;

		// Token: 0x0400088A RID: 2186
		private static readonly Material.HasBufferImplDelegate HasBufferImplDelegateField;

		// Token: 0x0400088B RID: 2187
		private static readonly Material.HasConstantBufferImplDelegate HasConstantBufferImplDelegateField;

		// Token: 0x0400088C RID: 2188
		private static readonly Material.get_renderQueueDelegate get_renderQueueDelegateField;

		// Token: 0x0400088D RID: 2189
		private static readonly Material.IsKeywordEnabledDelegate IsKeywordEnabledDelegateField;

		// Token: 0x0400088E RID: 2190
		private static readonly Material.get_globalIlluminationFlagsDelegate get_globalIlluminationFlagsDelegateField;

		// Token: 0x0400088F RID: 2191
		private static readonly Material.set_globalIlluminationFlagsDelegate set_globalIlluminationFlagsDelegateField;

		// Token: 0x04000890 RID: 2192
		private static readonly Material.get_doubleSidedGIDelegate get_doubleSidedGIDelegateField;

		// Token: 0x04000891 RID: 2193
		private static readonly Material.set_doubleSidedGIDelegate set_doubleSidedGIDelegateField;

		// Token: 0x04000892 RID: 2194
		private static readonly Material.SetShaderPassEnabledDelegate SetShaderPassEnabledDelegateField;

		// Token: 0x04000893 RID: 2195
		private static readonly Material.GetShaderPassEnabledDelegate GetShaderPassEnabledDelegateField;

		// Token: 0x04000894 RID: 2196
		private static readonly Material.GetPassNameDelegate GetPassNameDelegateField;

		// Token: 0x04000895 RID: 2197
		private static readonly Material.SetOverrideTagDelegate SetOverrideTagDelegateField;

		// Token: 0x04000896 RID: 2198
		private static readonly Material.LerpDelegate LerpDelegateField;

		// Token: 0x04000897 RID: 2199
		private static readonly Material.CopyMatchingPropertiesFromMaterialDelegate CopyMatchingPropertiesFromMaterialDelegateField;

		// Token: 0x04000898 RID: 2200
		private static readonly Material.GetTexturePropertyNamesDelegate GetTexturePropertyNamesDelegateField;

		// Token: 0x04000899 RID: 2201
		private static readonly Material.GetTexturePropertyNameIDsDelegate GetTexturePropertyNameIDsDelegateField;

		// Token: 0x0400089A RID: 2202
		private static readonly Material.GetTexturePropertyNamesInternalDelegate GetTexturePropertyNamesInternalDelegateField;

		// Token: 0x0400089B RID: 2203
		private static readonly Material.GetTexturePropertyNameIDsInternalDelegate GetTexturePropertyNameIDsInternalDelegateField;

		// Token: 0x0400089C RID: 2204
		private static readonly Material.SetIntImplDelegate SetIntImplDelegateField;

		// Token: 0x0400089D RID: 2205
		private static readonly Material.SetRenderTextureImplDelegate SetRenderTextureImplDelegateField;

		// Token: 0x0400089E RID: 2206
		private static readonly Material.SetBufferImplDelegate SetBufferImplDelegateField;

		// Token: 0x0400089F RID: 2207
		private static readonly Material.SetConstantGraphicsBufferImplDelegate SetConstantGraphicsBufferImplDelegateField;

		// Token: 0x040008A0 RID: 2208
		private static readonly Material.GetIntImplDelegate GetIntImplDelegateField;

		// Token: 0x040008A1 RID: 2209
		private static readonly Material.SetFloatArrayImplDelegate SetFloatArrayImplDelegateField;

		// Token: 0x040008A2 RID: 2210
		private static readonly Material.SetColorArrayImplDelegate SetColorArrayImplDelegateField;

		// Token: 0x040008A3 RID: 2211
		private static readonly Material.GetFloatArrayImplDelegate GetFloatArrayImplDelegateField;

		// Token: 0x040008A4 RID: 2212
		private static readonly Material.GetVectorArrayImplDelegate GetVectorArrayImplDelegateField;

		// Token: 0x040008A5 RID: 2213
		private static readonly Material.GetColorArrayImplDelegate GetColorArrayImplDelegateField;

		// Token: 0x040008A6 RID: 2214
		private static readonly Material.GetMatrixArrayImplDelegate GetMatrixArrayImplDelegateField;

		// Token: 0x040008A7 RID: 2215
		private static readonly Material.GetFloatArrayCountImplDelegate GetFloatArrayCountImplDelegateField;

		// Token: 0x040008A8 RID: 2216
		private static readonly Material.GetVectorArrayCountImplDelegate GetVectorArrayCountImplDelegateField;

		// Token: 0x040008A9 RID: 2217
		private static readonly Material.GetColorArrayCountImplDelegate GetColorArrayCountImplDelegateField;

		// Token: 0x040008AA RID: 2218
		private static readonly Material.GetMatrixArrayCountImplDelegate GetMatrixArrayCountImplDelegateField;

		// Token: 0x040008AB RID: 2219
		private static readonly Material.ExtractFloatArrayImplDelegate ExtractFloatArrayImplDelegateField;

		// Token: 0x040008AC RID: 2220
		private static readonly Material.ExtractVectorArrayImplDelegate ExtractVectorArrayImplDelegateField;

		// Token: 0x040008AD RID: 2221
		private static readonly Material.ExtractColorArrayImplDelegate ExtractColorArrayImplDelegateField;

		// Token: 0x040008AE RID: 2222
		private static readonly Material.ExtractMatrixArrayImplDelegate ExtractMatrixArrayImplDelegateField;

		// Token: 0x040008AF RID: 2223
		private static readonly Material.GetMatrixImpl_InjectedDelegate GetMatrixImpl_InjectedDelegateField;

		// Token: 0x02000327 RID: 807
		// (Invoke) Token: 0x06001084 RID: 4228
		private delegate IntPtr GetDefaultMaterialDelegate();

		// Token: 0x02000328 RID: 808
		// (Invoke) Token: 0x06001086 RID: 4230
		private delegate IntPtr GetDefaultParticleMaterialDelegate();

		// Token: 0x02000329 RID: 809
		// (Invoke) Token: 0x06001088 RID: 4232
		private delegate IntPtr GetDefaultLineMaterialDelegate();

		// Token: 0x0200032A RID: 810
		// (Invoke) Token: 0x0600108A RID: 4234
		private delegate bool HasFloatImplDelegate(IntPtr @this, int name);

		// Token: 0x0200032B RID: 811
		// (Invoke) Token: 0x0600108C RID: 4236
		private delegate bool HasIntImplDelegate(IntPtr @this, int name);

		// Token: 0x0200032C RID: 812
		// (Invoke) Token: 0x0600108E RID: 4238
		private delegate bool HasTextureImplDelegate(IntPtr @this, int name);

		// Token: 0x0200032D RID: 813
		// (Invoke) Token: 0x06001090 RID: 4240
		private delegate bool HasMatrixImplDelegate(IntPtr @this, int name);

		// Token: 0x0200032E RID: 814
		// (Invoke) Token: 0x06001092 RID: 4242
		private delegate bool HasVectorImplDelegate(IntPtr @this, int name);

		// Token: 0x0200032F RID: 815
		// (Invoke) Token: 0x06001094 RID: 4244
		private delegate bool HasBufferImplDelegate(IntPtr @this, int name);

		// Token: 0x02000330 RID: 816
		// (Invoke) Token: 0x06001096 RID: 4246
		private delegate bool HasConstantBufferImplDelegate(IntPtr @this, int name);

		// Token: 0x02000331 RID: 817
		// (Invoke) Token: 0x06001098 RID: 4248
		private delegate int get_renderQueueDelegate(IntPtr @this);

		// Token: 0x02000332 RID: 818
		// (Invoke) Token: 0x0600109A RID: 4250
		private delegate bool IsKeywordEnabledDelegate(IntPtr @this, IntPtr keyword);

		// Token: 0x02000333 RID: 819
		// (Invoke) Token: 0x0600109C RID: 4252
		private delegate MaterialGlobalIlluminationFlags get_globalIlluminationFlagsDelegate(IntPtr @this);

		// Token: 0x02000334 RID: 820
		// (Invoke) Token: 0x0600109E RID: 4254
		private delegate void set_globalIlluminationFlagsDelegate(IntPtr @this, MaterialGlobalIlluminationFlags value);

		// Token: 0x02000335 RID: 821
		// (Invoke) Token: 0x060010A0 RID: 4256
		private delegate bool get_doubleSidedGIDelegate(IntPtr @this);

		// Token: 0x02000336 RID: 822
		// (Invoke) Token: 0x060010A2 RID: 4258
		private delegate void set_doubleSidedGIDelegate(IntPtr @this, bool value);

		// Token: 0x02000337 RID: 823
		// (Invoke) Token: 0x060010A4 RID: 4260
		private delegate void SetShaderPassEnabledDelegate(IntPtr @this, IntPtr passName, bool enabled);

		// Token: 0x02000338 RID: 824
		// (Invoke) Token: 0x060010A6 RID: 4262
		private delegate bool GetShaderPassEnabledDelegate(IntPtr @this, IntPtr passName);

		// Token: 0x02000339 RID: 825
		// (Invoke) Token: 0x060010A8 RID: 4264
		private delegate IntPtr GetPassNameDelegate(IntPtr @this, int pass);

		// Token: 0x0200033A RID: 826
		// (Invoke) Token: 0x060010AA RID: 4266
		private delegate void SetOverrideTagDelegate(IntPtr @this, IntPtr tag, IntPtr val);

		// Token: 0x0200033B RID: 827
		// (Invoke) Token: 0x060010AC RID: 4268
		private delegate void LerpDelegate(IntPtr @this, IntPtr start, IntPtr end, float t);

		// Token: 0x0200033C RID: 828
		// (Invoke) Token: 0x060010AE RID: 4270
		private delegate void CopyMatchingPropertiesFromMaterialDelegate(IntPtr @this, IntPtr mat);

		// Token: 0x0200033D RID: 829
		// (Invoke) Token: 0x060010B0 RID: 4272
		private delegate IntPtr GetTexturePropertyNamesDelegate(IntPtr @this);

		// Token: 0x0200033E RID: 830
		// (Invoke) Token: 0x060010B2 RID: 4274
		private delegate IntPtr GetTexturePropertyNameIDsDelegate(IntPtr @this);

		// Token: 0x0200033F RID: 831
		// (Invoke) Token: 0x060010B4 RID: 4276
		private delegate void GetTexturePropertyNamesInternalDelegate(IntPtr @this, IntPtr outNames);

		// Token: 0x02000340 RID: 832
		// (Invoke) Token: 0x060010B6 RID: 4278
		private delegate void GetTexturePropertyNameIDsInternalDelegate(IntPtr @this, IntPtr outNames);

		// Token: 0x02000341 RID: 833
		// (Invoke) Token: 0x060010B8 RID: 4280
		private delegate void SetIntImplDelegate(IntPtr @this, int name, int value);

		// Token: 0x02000342 RID: 834
		// (Invoke) Token: 0x060010BA RID: 4282
		private delegate void SetRenderTextureImplDelegate(IntPtr @this, int name, IntPtr value, UnityEngine.Rendering.RenderTextureSubElement element);

		// Token: 0x02000343 RID: 835
		// (Invoke) Token: 0x060010BC RID: 4284
		private delegate void SetBufferImplDelegate(IntPtr @this, int name, IntPtr value);

		// Token: 0x02000344 RID: 836
		// (Invoke) Token: 0x060010BE RID: 4286
		private delegate void SetConstantGraphicsBufferImplDelegate(IntPtr @this, int name, IntPtr value, int offset, int size);

		// Token: 0x02000345 RID: 837
		// (Invoke) Token: 0x060010C0 RID: 4288
		private delegate int GetIntImplDelegate(IntPtr @this, int name);

		// Token: 0x02000346 RID: 838
		// (Invoke) Token: 0x060010C2 RID: 4290
		private delegate void SetFloatArrayImplDelegate(IntPtr @this, int name, IntPtr values, int count);

		// Token: 0x02000347 RID: 839
		// (Invoke) Token: 0x060010C4 RID: 4292
		private delegate void SetColorArrayImplDelegate(IntPtr @this, int name, IntPtr values, int count);

		// Token: 0x02000348 RID: 840
		// (Invoke) Token: 0x060010C6 RID: 4294
		private delegate IntPtr GetFloatArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x02000349 RID: 841
		// (Invoke) Token: 0x060010C8 RID: 4296
		private delegate IntPtr GetVectorArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x0200034A RID: 842
		// (Invoke) Token: 0x060010CA RID: 4298
		private delegate IntPtr GetColorArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x0200034B RID: 843
		// (Invoke) Token: 0x060010CC RID: 4300
		private delegate IntPtr GetMatrixArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x0200034C RID: 844
		// (Invoke) Token: 0x060010CE RID: 4302
		private delegate int GetFloatArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x0200034D RID: 845
		// (Invoke) Token: 0x060010D0 RID: 4304
		private delegate int GetVectorArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x0200034E RID: 846
		// (Invoke) Token: 0x060010D2 RID: 4306
		private delegate int GetColorArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x0200034F RID: 847
		// (Invoke) Token: 0x060010D4 RID: 4308
		private delegate int GetMatrixArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x02000350 RID: 848
		// (Invoke) Token: 0x060010D6 RID: 4310
		private delegate void ExtractFloatArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x02000351 RID: 849
		// (Invoke) Token: 0x060010D8 RID: 4312
		private delegate void ExtractVectorArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x02000352 RID: 850
		// (Invoke) Token: 0x060010DA RID: 4314
		private delegate void ExtractColorArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x02000353 RID: 851
		// (Invoke) Token: 0x060010DC RID: 4316
		private delegate void ExtractMatrixArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x02000354 RID: 852
		// (Invoke) Token: 0x060010DE RID: 4318
		private delegate void GetMatrixImpl_InjectedDelegate(IntPtr @this, int name, [Out] IntPtr ret);
	}
}
