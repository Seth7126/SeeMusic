using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x0200011A RID: 282
	public class NoObjectsEncoder : ParseEncoder
	{
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00036494 File Offset: 0x00034694
		public unsafe static NoObjectsEncoder Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024849, XrefRangeEnd = 1024853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoObjectsEncoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_NoObjectsEncoder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NoObjectsEncoder>(intPtr3) : null;
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x000364DC File Offset: 0x000346DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024853, XrefRangeEnd = 1024868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IDictionary<string, Object> EncodeParseObject(ParseObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoObjectsEncoder.NativeMethodInfoPtr_EncodeParseObject_Protected_Virtual_IDictionary_2_String_Object_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00036554 File Offset: 0x00034754
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoObjectsEncoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoObjectsEncoder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x000365A0 File Offset: 0x000347A0
		// Note: this type is marked as 'beforefieldinit'.
		static NoObjectsEncoder()
		{
			Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "NoObjectsEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr);
			NoObjectsEncoder.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr, "instance");
			NoObjectsEncoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_NoObjectsEncoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr, 100664529);
			NoObjectsEncoder.NativeMethodInfoPtr_EncodeParseObject_Protected_Virtual_IDictionary_2_String_Object_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr, 100664530);
			NoObjectsEncoder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoObjectsEncoder>.NativeClassPtr, 100664531);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00036620 File Offset: 0x00034820
		public NoObjectsEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0003662C File Offset: 0x0003482C
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x00036657 File Offset: 0x00034857
		public unsafe static NoObjectsEncoder instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NoObjectsEncoder.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoObjectsEncoder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NoObjectsEncoder.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_NoObjectsEncoder_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_EncodeParseObject_Protected_Virtual_IDictionary_2_String_Object_ParseObject_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
