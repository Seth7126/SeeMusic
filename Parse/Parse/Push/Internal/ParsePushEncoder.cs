using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Push.Internal
{
	// Token: 0x020000BD RID: 189
	public class ParsePushEncoder : Object
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x000250B8 File Offset: 0x000232B8
		public unsafe static ParsePushEncoder Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019231, XrefRangeEnd = 1019235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushEncoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParsePushEncoder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParsePushEncoder>(intPtr3) : null;
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00025100 File Offset: 0x00023300
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePushEncoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushEncoder.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0002514C File Offset: 0x0002334C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1019350, RefRangeEnd = 1019352, XrefRangeStart = 1019235, XrefRangeEnd = 1019350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> Encode(IPushState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushEncoder.NativeMethodInfoPtr_Encode_Public_IDictionary_2_String_Object_IPushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x000251BC File Offset: 0x000233BC
		// Note: this type is marked as 'beforefieldinit'.
		static ParsePushEncoder()
		{
			Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "ParsePushEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr);
			ParsePushEncoder.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr, "instance");
			ParsePushEncoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParsePushEncoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr, 100664133);
			ParsePushEncoder.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr, 100664134);
			ParsePushEncoder.NativeMethodInfoPtr_Encode_Public_IDictionary_2_String_Object_IPushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushEncoder>.NativeClassPtr, 100664135);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00002409 File Offset: 0x00000609
		public ParsePushEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0002523C File Offset: 0x0002343C
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00025267 File Offset: 0x00023467
		public unsafe static ParsePushEncoder instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParsePushEncoder.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParsePushEncoder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParsePushEncoder.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParsePushEncoder_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_IDictionary_2_String_Object_IPushState_0;
	}
}
