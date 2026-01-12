using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EF RID: 1263
	public sealed class BinaryMethodCall : Object
	{
		// Token: 0x06003C97 RID: 15511 RVA: 0x0014D960 File Offset: 0x0014BB60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329639, RefRangeEnd = 1329640, XrefRangeStart = 1329606, XrefRangeEnd = 1329639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryMethodCall.NativeMethodInfoPtr_Write_Internal_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x0014D9BC File Offset: 0x0014BBBC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryMethodCall.NativeMethodInfoPtr_Dump_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C99 RID: 15513 RVA: 0x0014DA00 File Offset: 0x0014BC00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329641, RefRangeEnd = 1329642, XrefRangeStart = 1329640, XrefRangeEnd = 1329641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryMethodCall()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryMethodCall.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x0014DA4C File Offset: 0x0014BC4C
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryMethodCall()
		{
			Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryMethodCall");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr);
			BinaryMethodCall.NativeFieldInfoPtr_methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "methodName");
			BinaryMethodCall.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "typeName");
			BinaryMethodCall.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "args");
			BinaryMethodCall.NativeFieldInfoPtr_callContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "callContext");
			BinaryMethodCall.NativeFieldInfoPtr_argTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "argTypes");
			BinaryMethodCall.NativeFieldInfoPtr_bArgsPrimitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "bArgsPrimitive");
			BinaryMethodCall.NativeFieldInfoPtr_messageEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, "messageEnum");
			BinaryMethodCall.NativeMethodInfoPtr_Write_Internal_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, 100671641);
			BinaryMethodCall.NativeMethodInfoPtr_Dump_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, 100671642);
			BinaryMethodCall.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryMethodCall>.NativeClassPtr, 100671643);
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryMethodCall(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06003C9C RID: 15516 RVA: 0x0014DB44 File Offset: 0x0014BD44
		// (set) Token: 0x06003C9D RID: 15517 RVA: 0x0014DB6D File Offset: 0x0014BD6D
		public unsafe string methodName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_methodName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_methodName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06003C9E RID: 15518 RVA: 0x0014DB94 File Offset: 0x0014BD94
		// (set) Token: 0x06003C9F RID: 15519 RVA: 0x0014DBBD File Offset: 0x0014BDBD
		public unsafe string typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06003CA0 RID: 15520 RVA: 0x0014DBE4 File Offset: 0x0014BDE4
		// (set) Token: 0x06003CA1 RID: 15521 RVA: 0x0014DC18 File Offset: 0x0014BE18
		public unsafe Il2CppReferenceArray<Object> args
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_args);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x0014DC40 File Offset: 0x0014BE40
		// (set) Token: 0x06003CA3 RID: 15523 RVA: 0x0014DC74 File Offset: 0x0014BE74
		public unsafe Object callContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_callContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_callContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x0014DC9C File Offset: 0x0014BE9C
		// (set) Token: 0x06003CA5 RID: 15525 RVA: 0x0014DCD0 File Offset: 0x0014BED0
		public unsafe Il2CppReferenceArray<Type> argTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_argTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_argTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x0014DCF8 File Offset: 0x0014BEF8
		// (set) Token: 0x06003CA7 RID: 15527 RVA: 0x0014DD20 File Offset: 0x0014BF20
		public unsafe bool bArgsPrimitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_bArgsPrimitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_bArgsPrimitive)) = value;
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x0014DD44 File Offset: 0x0014BF44
		// (set) Token: 0x06003CA9 RID: 15529 RVA: 0x0014DD6C File Offset: 0x0014BF6C
		public unsafe MessageEnum messageEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_messageEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodCall.NativeFieldInfoPtr_messageEnum)) = value;
			}
		}

		// Token: 0x040033A5 RID: 13221
		private static readonly IntPtr NativeFieldInfoPtr_methodName;

		// Token: 0x040033A6 RID: 13222
		private static readonly IntPtr NativeFieldInfoPtr_typeName;

		// Token: 0x040033A7 RID: 13223
		private static readonly IntPtr NativeFieldInfoPtr_args;

		// Token: 0x040033A8 RID: 13224
		private static readonly IntPtr NativeFieldInfoPtr_callContext;

		// Token: 0x040033A9 RID: 13225
		private static readonly IntPtr NativeFieldInfoPtr_argTypes;

		// Token: 0x040033AA RID: 13226
		private static readonly IntPtr NativeFieldInfoPtr_bArgsPrimitive;

		// Token: 0x040033AB RID: 13227
		private static readonly IntPtr NativeFieldInfoPtr_messageEnum;

		// Token: 0x040033AC RID: 13228
		private static readonly IntPtr NativeMethodInfoPtr_Write_Internal_Void___BinaryWriter_0;

		// Token: 0x040033AD RID: 13229
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Internal_Void_0;

		// Token: 0x040033AE RID: 13230
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
