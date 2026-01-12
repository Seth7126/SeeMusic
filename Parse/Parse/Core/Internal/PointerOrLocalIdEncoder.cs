using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x02000120 RID: 288
	public class PointerOrLocalIdEncoder : ParseEncoder
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x0003738C File Offset: 0x0003558C
		public unsafe static PointerOrLocalIdEncoder Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025445, XrefRangeEnd = 1025449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerOrLocalIdEncoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_PointerOrLocalIdEncoder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerOrLocalIdEncoder>(intPtr3) : null;
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000373D4 File Offset: 0x000355D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025449, XrefRangeEnd = 1025473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IDictionary<string, Object> EncodeParseObject(ParseObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerOrLocalIdEncoder.NativeMethodInfoPtr_EncodeParseObject_Protected_Virtual_IDictionary_2_String_Object_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0003744C File Offset: 0x0003564C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerOrLocalIdEncoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerOrLocalIdEncoder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00037498 File Offset: 0x00035698
		// Note: this type is marked as 'beforefieldinit'.
		static PointerOrLocalIdEncoder()
		{
			Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "PointerOrLocalIdEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr);
			PointerOrLocalIdEncoder.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr, "instance");
			PointerOrLocalIdEncoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_PointerOrLocalIdEncoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr, 100664556);
			PointerOrLocalIdEncoder.NativeMethodInfoPtr_EncodeParseObject_Protected_Virtual_IDictionary_2_String_Object_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr, 100664557);
			PointerOrLocalIdEncoder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerOrLocalIdEncoder>.NativeClassPtr, 100664558);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00036620 File Offset: 0x00034820
		public PointerOrLocalIdEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00037518 File Offset: 0x00035718
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00037543 File Offset: 0x00035743
		public unsafe static PointerOrLocalIdEncoder instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerOrLocalIdEncoder.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PointerOrLocalIdEncoder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerOrLocalIdEncoder.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_PointerOrLocalIdEncoder_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_EncodeParseObject_Protected_Virtual_IDictionary_2_String_Object_ParseObject_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
