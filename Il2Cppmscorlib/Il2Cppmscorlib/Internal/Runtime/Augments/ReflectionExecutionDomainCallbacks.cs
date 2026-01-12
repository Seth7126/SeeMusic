using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000093 RID: 147
	public class ReflectionExecutionDomainCallbacks : Object
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x0001F15C File Offset: 0x0001D35C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192842, XrefRangeEnd = 1192846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CreateMissingMetadataException(Type attributeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionExecutionDomainCallbacks.NativeMethodInfoPtr_CreateMissingMetadataException_Internal_Exception_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001F1CC File Offset: 0x0001D3CC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionExecutionDomainCallbacks()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionExecutionDomainCallbacks>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionExecutionDomainCallbacks.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001F218 File Offset: 0x0001D418
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionExecutionDomainCallbacks()
		{
			Il2CppClassPointerStore<ReflectionExecutionDomainCallbacks>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Internal.Runtime.Augments", "ReflectionExecutionDomainCallbacks");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionExecutionDomainCallbacks>.NativeClassPtr);
			ReflectionExecutionDomainCallbacks.NativeMethodInfoPtr_CreateMissingMetadataException_Internal_Exception_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionExecutionDomainCallbacks>.NativeClassPtr, 100663947);
			ReflectionExecutionDomainCallbacks.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionExecutionDomainCallbacks>.NativeClassPtr, 100663948);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0000215C File Offset: 0x0000035C
		public ReflectionExecutionDomainCallbacks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeMethodInfoPtr_CreateMissingMetadataException_Internal_Exception_Type_0;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
