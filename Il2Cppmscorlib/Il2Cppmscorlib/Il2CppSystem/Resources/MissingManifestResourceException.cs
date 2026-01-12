using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005C6 RID: 1478
	[Serializable]
	public class MissingManifestResourceException : SystemException
	{
		// Token: 0x06004507 RID: 17671 RVA: 0x00173B68 File Offset: 0x00171D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339034, XrefRangeEnd = 1339037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingManifestResourceException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingManifestResourceException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingManifestResourceException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x00173BB4 File Offset: 0x00171DB4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingManifestResourceException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingManifestResourceException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingManifestResourceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004509 RID: 17673 RVA: 0x00173C34 File Offset: 0x00171E34
		// Note: this type is marked as 'beforefieldinit'.
		static MissingManifestResourceException()
		{
			Il2CppClassPointerStore<MissingManifestResourceException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "MissingManifestResourceException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MissingManifestResourceException>.NativeClassPtr);
			MissingManifestResourceException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingManifestResourceException>.NativeClassPtr, 100672414);
			MissingManifestResourceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingManifestResourceException>.NativeClassPtr, 100672415);
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x0000B268 File Offset: 0x00009468
		public MissingManifestResourceException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400395A RID: 14682
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400395B RID: 14683
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
