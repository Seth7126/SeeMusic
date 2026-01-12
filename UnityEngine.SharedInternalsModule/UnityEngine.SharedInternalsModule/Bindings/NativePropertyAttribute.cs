using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000F RID: 15
	public class NativePropertyAttribute : NativeMethodAttribute
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000036B0 File Offset: 0x000018B0
		public unsafe TargetType TargetType
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePropertyAttribute.NativeMethodInfoPtr_set_TargetType_Public_set_Void_TargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003704 File Offset: 0x00001904
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativePropertyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003750 File Offset: 0x00001950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180636, XrefRangeEnd = 1180637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativePropertyAttribute(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000037B4 File Offset: 0x000019B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180637, XrefRangeEnd = 1180638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativePropertyAttribute(string name, bool isFree, TargetType targetType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFree;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_TargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000383C File Offset: 0x00001A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180638, XrefRangeEnd = 1180639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativePropertyAttribute(string name, bool isFree, TargetType targetType, bool isThreadSafe)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFree;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isThreadSafe;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_TargetType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000038D8 File Offset: 0x00001AD8
		// Note: this type is marked as 'beforefieldinit'.
		static NativePropertyAttribute()
		{
			Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SharedInternalsModule.dll", "UnityEngine.Bindings", "NativePropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr);
			NativePropertyAttribute.NativeFieldInfoPtr_field_Private_TargetType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr, "<TargetType>k__BackingField");
			NativePropertyAttribute.NativeMethodInfoPtr_set_TargetType_Public_set_Void_TargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr, 100663328);
			NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr, 100663329);
			NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr, 100663330);
			NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_TargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr, 100663331);
			NativePropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_TargetType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePropertyAttribute>.NativeClassPtr, 100663332);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003980 File Offset: 0x00001B80
		public NativePropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000071 RID: 113 RVA: 0x0000398C File Offset: 0x00001B8C
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000039B4 File Offset: 0x00001BB4
		public unsafe TargetType field_Private_TargetType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativePropertyAttribute.NativeFieldInfoPtr_field_Private_TargetType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativePropertyAttribute.NativeFieldInfoPtr_field_Private_TargetType_0)) = value;
			}
		}

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TargetType_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetType_Public_set_Void_TargetType_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_TargetType_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_TargetType_Boolean_0;
	}
}
