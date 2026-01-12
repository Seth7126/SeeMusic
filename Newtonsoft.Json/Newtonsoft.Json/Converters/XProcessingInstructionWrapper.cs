using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000144 RID: 324
	public class XProcessingInstructionWrapper : XObjectWrapper
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x0005D924 File Offset: 0x0005BB24
		public unsafe XProcessingInstruction ProcessingInstruction
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900100, XrefRangeEnd = 900102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XProcessingInstructionWrapper.NativeMethodInfoPtr_get_ProcessingInstruction_Private_get_XProcessingInstruction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XProcessingInstruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0005D97C File Offset: 0x0005BB7C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XProcessingInstructionWrapper(XProcessingInstruction processingInstruction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processingInstruction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XProcessingInstructionWrapper.NativeMethodInfoPtr__ctor_Public_Void_XProcessingInstruction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0005D9E0 File Offset: 0x0005BBE0
		public unsafe override string LocalName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900102, XrefRangeEnd = 900104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XProcessingInstructionWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0005DA38 File Offset: 0x0005BC38
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900104, XrefRangeEnd = 900106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XProcessingInstructionWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0005DA90 File Offset: 0x0005BC90
		// Note: this type is marked as 'beforefieldinit'.
		static XProcessingInstructionWrapper()
		{
			Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XProcessingInstructionWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr);
			XProcessingInstructionWrapper.NativeMethodInfoPtr_get_ProcessingInstruction_Private_get_XProcessingInstruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr, 100665583);
			XProcessingInstructionWrapper.NativeMethodInfoPtr__ctor_Public_Void_XProcessingInstruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr, 100665584);
			XProcessingInstructionWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr, 100665585);
			XProcessingInstructionWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XProcessingInstructionWrapper>.NativeClassPtr, 100665586);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public XProcessingInstructionWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CA0 RID: 3232
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessingInstruction_Private_get_XProcessingInstruction_0;

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XProcessingInstruction_0;

		// Token: 0x04000CA2 RID: 3234
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0;

		// Token: 0x04000CA3 RID: 3235
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;
	}
}
