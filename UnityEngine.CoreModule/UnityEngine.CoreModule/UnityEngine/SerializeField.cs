using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020005C8 RID: 1480
	public sealed class SerializeField : Attribute
	{
		// Token: 0x06001EB6 RID: 7862 RVA: 0x00063940 File Offset: 0x00061B40
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializeField()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializeField>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializeField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x0006398B File Offset: 0x00061B8B
		// Note: this type is marked as 'beforefieldinit'.
		static SerializeField()
		{
			Il2CppClassPointerStore<SerializeField>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SerializeField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializeField>.NativeClassPtr);
			SerializeField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializeField>.NativeClassPtr, 100665583);
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000020D4 File Offset: 0x000002D4
		public SerializeField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001340 RID: 4928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
