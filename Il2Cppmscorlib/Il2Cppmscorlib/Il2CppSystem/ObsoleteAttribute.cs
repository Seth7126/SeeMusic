using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public sealed class ObsoleteAttribute : Attribute
	{
		// Token: 0x06000F95 RID: 3989 RVA: 0x0005E858 File Offset: 0x0005CA58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241119, XrefRangeEnd = 1241121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObsoleteAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObsoleteAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0005E8A4 File Offset: 0x0005CAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241121, XrefRangeEnd = 1241123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObsoleteAttribute(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObsoleteAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0005E908 File Offset: 0x0005CB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241123, XrefRangeEnd = 1241125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObsoleteAttribute(string message, bool error)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObsoleteAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x0005E980 File Offset: 0x0005CB80
		public unsafe string Message
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObsoleteAttribute.NativeMethodInfoPtr_get_Message_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0005E9CC File Offset: 0x0005CBCC
		// Note: this type is marked as 'beforefieldinit'.
		static ObsoleteAttribute()
		{
			Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ObsoleteAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr);
			ObsoleteAttribute.NativeFieldInfoPtr__message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr, "_message");
			ObsoleteAttribute.NativeFieldInfoPtr__error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr, "_error");
			ObsoleteAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr, 100665708);
			ObsoleteAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr, 100665709);
			ObsoleteAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr, 100665710);
			ObsoleteAttribute.NativeMethodInfoPtr_get_Message_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObsoleteAttribute>.NativeClassPtr, 100665711);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ObsoleteAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0005EA74 File Offset: 0x0005CC74
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0005EA9D File Offset: 0x0005CC9D
		public unsafe string _message
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObsoleteAttribute.NativeFieldInfoPtr__message);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObsoleteAttribute.NativeFieldInfoPtr__message), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0005EAC4 File Offset: 0x0005CCC4
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0005EAEC File Offset: 0x0005CCEC
		public unsafe bool _error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObsoleteAttribute.NativeFieldInfoPtr__error);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObsoleteAttribute.NativeFieldInfoPtr__error)) = value;
			}
		}

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeFieldInfoPtr__message;

		// Token: 0x04000E67 RID: 3687
		private static readonly IntPtr NativeFieldInfoPtr__error;

		// Token: 0x04000E68 RID: 3688
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E69 RID: 3689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000E6A RID: 3690
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x04000E6B RID: 3691
		private static readonly IntPtr NativeMethodInfoPtr_get_Message_Public_get_String_0;
	}
}
