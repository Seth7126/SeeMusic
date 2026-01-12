using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x020001F5 RID: 501
	public class MonoTypeInfo : Object
	{
		// Token: 0x060018E7 RID: 6375 RVA: 0x00098E18 File Offset: 0x00097018
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTypeInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoTypeInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTypeInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00098E64 File Offset: 0x00097064
		// Note: this type is marked as 'beforefieldinit'.
		static MonoTypeInfo()
		{
			Il2CppClassPointerStore<MonoTypeInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoTypeInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTypeInfo>.NativeClassPtr);
			MonoTypeInfo.NativeFieldInfoPtr_full_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTypeInfo>.NativeClassPtr, "full_name");
			MonoTypeInfo.NativeFieldInfoPtr_default_ctor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTypeInfo>.NativeClassPtr, "default_ctor");
			MonoTypeInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTypeInfo>.NativeClassPtr, 100667246);
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x0000215C File Offset: 0x0000035C
		public MonoTypeInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x00098ED0 File Offset: 0x000970D0
		// (set) Token: 0x060018EB RID: 6379 RVA: 0x00098EF9 File Offset: 0x000970F9
		public unsafe string full_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTypeInfo.NativeFieldInfoPtr_full_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTypeInfo.NativeFieldInfoPtr_full_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x00098F20 File Offset: 0x00097120
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x00098F54 File Offset: 0x00097154
		public unsafe RuntimeConstructorInfo default_ctor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTypeInfo.NativeFieldInfoPtr_default_ctor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeConstructorInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTypeInfo.NativeFieldInfoPtr_default_ctor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001751 RID: 5969
		private static readonly IntPtr NativeFieldInfoPtr_full_name;

		// Token: 0x04001752 RID: 5970
		private static readonly IntPtr NativeFieldInfoPtr_default_ctor;

		// Token: 0x04001753 RID: 5971
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
