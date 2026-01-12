using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000FC RID: 252
	public class ReflectionValueProvider : Object
	{
		// Token: 0x06000C3B RID: 3131 RVA: 0x0004428C File Offset: 0x0004248C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 894360, RefRangeEnd = 894361, XrefRangeStart = 894355, XrefRangeEnd = 894360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionValueProvider(MemberInfo memberInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionValueProvider.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x000442F0 File Offset: 0x000424F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894361, XrefRangeEnd = 894365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetValue(Object target, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionValueProvider.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00044364 File Offset: 0x00042564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894365, XrefRangeEnd = 894372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetValue(Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionValueProvider.NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x000443D4 File Offset: 0x000425D4
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionValueProvider()
		{
			Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ReflectionValueProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr);
			ReflectionValueProvider.NativeFieldInfoPtr__memberInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr, "_memberInfo");
			ReflectionValueProvider.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr, 100664850);
			ReflectionValueProvider.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr, 100664851);
			ReflectionValueProvider.NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionValueProvider>.NativeClassPtr, 100664852);
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ReflectionValueProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00044454 File Offset: 0x00042654
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00044488 File Offset: 0x00042688
		public unsafe MemberInfo _memberInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionValueProvider.NativeFieldInfoPtr__memberInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionValueProvider.NativeFieldInfoPtr__memberInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeFieldInfoPtr__memberInfo;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_Object_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_Object_Object_0;
	}
}
