using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000040 RID: 64
	public class ImmediateModeException : Exception
	{
		// Token: 0x060002EA RID: 746 RVA: 0x0000F168 File Offset: 0x0000D368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623450, XrefRangeEnd = 623456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImmediateModeException(Exception inner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImmediateModeException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmediateModeException.NativeMethodInfoPtr__ctor_Public_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000F1CA File Offset: 0x0000D3CA
		// Note: this type is marked as 'beforefieldinit'.
		static ImmediateModeException()
		{
			Il2CppClassPointerStore<ImmediateModeException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ImmediateModeException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmediateModeException>.NativeClassPtr);
			ImmediateModeException.NativeMethodInfoPtr__ctor_Public_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmediateModeException>.NativeClassPtr, 100663609);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000F203 File Offset: 0x0000D403
		public ImmediateModeException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Exception_0;
	}
}
