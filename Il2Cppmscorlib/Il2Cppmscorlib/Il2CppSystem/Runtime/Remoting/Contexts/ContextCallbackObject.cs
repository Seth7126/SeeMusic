using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000450 RID: 1104
	public class ContextCallbackObject : ContextBoundObject
	{
		// Token: 0x06003631 RID: 13873 RVA: 0x0012E9C8 File Offset: 0x0012CBC8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoCallBack(CrossContextDelegate deleg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(deleg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextCallbackObject.NativeMethodInfoPtr_DoCallBack_Public_Void_CrossContextDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x0012EA24 File Offset: 0x0012CC24
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextCallbackObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextCallbackObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextCallbackObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x0012EA70 File Offset: 0x0012CC70
		// Note: this type is marked as 'beforefieldinit'.
		static ContextCallbackObject()
		{
			Il2CppClassPointerStore<ContextCallbackObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "ContextCallbackObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextCallbackObject>.NativeClassPtr);
			ContextCallbackObject.NativeMethodInfoPtr_DoCallBack_Public_Void_CrossContextDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextCallbackObject>.NativeClassPtr, 100670898);
			ContextCallbackObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextCallbackObject>.NativeClassPtr, 100670899);
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x0012EAC8 File Offset: 0x0012CCC8
		public ContextCallbackObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F13 RID: 12051
		private static readonly IntPtr NativeMethodInfoPtr_DoCallBack_Public_Void_CrossContextDelegate_0;

		// Token: 0x04002F14 RID: 12052
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
