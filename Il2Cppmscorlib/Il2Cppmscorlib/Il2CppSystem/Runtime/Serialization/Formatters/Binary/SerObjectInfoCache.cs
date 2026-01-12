using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000505 RID: 1285
	public sealed class SerObjectInfoCache : Object
	{
		// Token: 0x06003F09 RID: 16137 RVA: 0x001587EC File Offset: 0x001569EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerObjectInfoCache(string typeName, string assemblyName, bool hasTypeForwardedFrom)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasTypeForwardedFrom;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerObjectInfoCache.NativeMethodInfoPtr__ctor_Internal_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x0015887C File Offset: 0x00156A7C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1331580, RefRangeEnd = 1331586, XrefRangeStart = 1331573, XrefRangeEnd = 1331580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerObjectInfoCache(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerObjectInfoCache.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x001588E0 File Offset: 0x00156AE0
		// Note: this type is marked as 'beforefieldinit'.
		static SerObjectInfoCache()
		{
			Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "SerObjectInfoCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr);
			SerObjectInfoCache.NativeFieldInfoPtr_fullTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, "fullTypeName");
			SerObjectInfoCache.NativeFieldInfoPtr_assemblyString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, "assemblyString");
			SerObjectInfoCache.NativeFieldInfoPtr_hasTypeForwardedFrom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, "hasTypeForwardedFrom");
			SerObjectInfoCache.NativeFieldInfoPtr_memberInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, "memberInfos");
			SerObjectInfoCache.NativeFieldInfoPtr_memberNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, "memberNames");
			SerObjectInfoCache.NativeFieldInfoPtr_memberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, "memberTypes");
			SerObjectInfoCache.NativeMethodInfoPtr__ctor_Internal_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, 100671829);
			SerObjectInfoCache.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerObjectInfoCache>.NativeClassPtr, 100671830);
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x0000215C File Offset: 0x0000035C
		public SerObjectInfoCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x001589B0 File Offset: 0x00156BB0
		// (set) Token: 0x06003F0E RID: 16142 RVA: 0x001589D9 File Offset: 0x00156BD9
		public unsafe string fullTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_fullTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_fullTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x00158A00 File Offset: 0x00156C00
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x00158A29 File Offset: 0x00156C29
		public unsafe string assemblyString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_assemblyString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_assemblyString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x00158A50 File Offset: 0x00156C50
		// (set) Token: 0x06003F12 RID: 16146 RVA: 0x00158A78 File Offset: 0x00156C78
		public unsafe bool hasTypeForwardedFrom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_hasTypeForwardedFrom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_hasTypeForwardedFrom)) = value;
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06003F13 RID: 16147 RVA: 0x00158A9C File Offset: 0x00156C9C
		// (set) Token: 0x06003F14 RID: 16148 RVA: 0x00158AD0 File Offset: 0x00156CD0
		public unsafe Il2CppReferenceArray<MemberInfo> memberInfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_memberInfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MemberInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_memberInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06003F15 RID: 16149 RVA: 0x00158AF8 File Offset: 0x00156CF8
		// (set) Token: 0x06003F16 RID: 16150 RVA: 0x00158B2C File Offset: 0x00156D2C
		public unsafe Il2CppStringArray memberNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_memberNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_memberNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x00158B54 File Offset: 0x00156D54
		// (set) Token: 0x06003F18 RID: 16152 RVA: 0x00158B88 File Offset: 0x00156D88
		public unsafe Il2CppReferenceArray<Type> memberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_memberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoCache.NativeFieldInfoPtr_memberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003524 RID: 13604
		private static readonly IntPtr NativeFieldInfoPtr_fullTypeName;

		// Token: 0x04003525 RID: 13605
		private static readonly IntPtr NativeFieldInfoPtr_assemblyString;

		// Token: 0x04003526 RID: 13606
		private static readonly IntPtr NativeFieldInfoPtr_hasTypeForwardedFrom;

		// Token: 0x04003527 RID: 13607
		private static readonly IntPtr NativeFieldInfoPtr_memberInfos;

		// Token: 0x04003528 RID: 13608
		private static readonly IntPtr NativeFieldInfoPtr_memberNames;

		// Token: 0x04003529 RID: 13609
		private static readonly IntPtr NativeFieldInfoPtr_memberTypes;

		// Token: 0x0400352A RID: 13610
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_Boolean_0;

		// Token: 0x0400352B RID: 13611
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;
	}
}
