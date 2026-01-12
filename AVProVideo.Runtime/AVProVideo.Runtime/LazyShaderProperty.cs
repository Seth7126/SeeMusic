using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200008B RID: 139
	public sealed class LazyShaderProperty : ValueType
	{
		// Token: 0x06000976 RID: 2422 RVA: 0x00031948 File Offset: 0x0002FB48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 887064, RefRangeEnd = 887070, XrefRangeStart = 887064, XrefRangeEnd = 887070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LazyShaderProperty(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyShaderProperty.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x000319B0 File Offset: 0x0002FBB0
		public unsafe string Name
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyShaderProperty.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00031A00 File Offset: 0x0002FC00
		public unsafe int Id
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1061137, RefRangeEnd = 1061147, XrefRangeStart = 1061136, XrefRangeEnd = 1061137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyShaderProperty.NativeMethodInfoPtr_get_Id_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00031A58 File Offset: 0x0002FC58
		// Note: this type is marked as 'beforefieldinit'.
		static LazyShaderProperty()
		{
			Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "LazyShaderProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr);
			LazyShaderProperty.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, "_name");
			LazyShaderProperty.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, "_id");
			LazyShaderProperty.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, 100664573);
			LazyShaderProperty.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, 100664574);
			LazyShaderProperty.NativeMethodInfoPtr_get_Id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, 100664575);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002C977 File Offset: 0x0002AB77
		public LazyShaderProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00031AEC File Offset: 0x0002FCEC
		public LazyShaderProperty()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr))
		{
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x00031B00 File Offset: 0x0002FD00
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x00031B29 File Offset: 0x0002FD29
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyShaderProperty.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyShaderProperty.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00031B50 File Offset: 0x0002FD50
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x00031B78 File Offset: 0x0002FD78
		public unsafe int _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyShaderProperty.NativeFieldInfoPtr__id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyShaderProperty.NativeFieldInfoPtr__id)) = value;
			}
		}

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_Int32_0;
	}
}
