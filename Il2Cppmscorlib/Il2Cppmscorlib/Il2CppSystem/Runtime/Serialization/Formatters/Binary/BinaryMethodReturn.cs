using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F0 RID: 1264
	public sealed class BinaryMethodReturn : Object
	{
		// Token: 0x06003CAA RID: 15530 RVA: 0x0014DD90 File Offset: 0x0014BF90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329643, RefRangeEnd = 1329644, XrefRangeStart = 1329642, XrefRangeEnd = 1329643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryMethodReturn()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryMethodReturn.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x0014DDDC File Offset: 0x0014BFDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329684, RefRangeEnd = 1329685, XrefRangeStart = 1329644, XrefRangeEnd = 1329684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryMethodReturn.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x0014DE38 File Offset: 0x0014C038
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryMethodReturn.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x0014DE7C File Offset: 0x0014C07C
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryMethodReturn()
		{
			Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryMethodReturn");
			BinaryMethodReturn.NativeFieldInfoPtr_returnValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "returnValue");
			BinaryMethodReturn.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "args");
			BinaryMethodReturn.NativeFieldInfoPtr_callContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "callContext");
			BinaryMethodReturn.NativeFieldInfoPtr_argTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "argTypes");
			BinaryMethodReturn.NativeFieldInfoPtr_bArgsPrimitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "bArgsPrimitive");
			BinaryMethodReturn.NativeFieldInfoPtr_messageEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "messageEnum");
			BinaryMethodReturn.NativeFieldInfoPtr_returnType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "returnType");
			BinaryMethodReturn.NativeFieldInfoPtr_instanceOfVoid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, "instanceOfVoid");
			BinaryMethodReturn.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, 100671645);
			BinaryMethodReturn.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, 100671646);
			BinaryMethodReturn.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryMethodReturn>.NativeClassPtr, 100671647);
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryMethodReturn(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06003CAF RID: 15535 RVA: 0x0014DF80 File Offset: 0x0014C180
		// (set) Token: 0x06003CB0 RID: 15536 RVA: 0x0014DFB4 File Offset: 0x0014C1B4
		public unsafe Object returnValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_returnValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_returnValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06003CB1 RID: 15537 RVA: 0x0014DFDC File Offset: 0x0014C1DC
		// (set) Token: 0x06003CB2 RID: 15538 RVA: 0x0014E010 File Offset: 0x0014C210
		public unsafe Il2CppReferenceArray<Object> args
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_args);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06003CB3 RID: 15539 RVA: 0x0014E038 File Offset: 0x0014C238
		// (set) Token: 0x06003CB4 RID: 15540 RVA: 0x0014E06C File Offset: 0x0014C26C
		public unsafe Object callContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_callContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_callContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x0014E094 File Offset: 0x0014C294
		// (set) Token: 0x06003CB6 RID: 15542 RVA: 0x0014E0C8 File Offset: 0x0014C2C8
		public unsafe Il2CppReferenceArray<Type> argTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_argTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_argTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x0014E0F0 File Offset: 0x0014C2F0
		// (set) Token: 0x06003CB8 RID: 15544 RVA: 0x0014E118 File Offset: 0x0014C318
		public unsafe bool bArgsPrimitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_bArgsPrimitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_bArgsPrimitive)) = value;
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x0014E13C File Offset: 0x0014C33C
		// (set) Token: 0x06003CBA RID: 15546 RVA: 0x0014E164 File Offset: 0x0014C364
		public unsafe MessageEnum messageEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_messageEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_messageEnum)) = value;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06003CBB RID: 15547 RVA: 0x0014E188 File Offset: 0x0014C388
		// (set) Token: 0x06003CBC RID: 15548 RVA: 0x0014E1BC File Offset: 0x0014C3BC
		public unsafe Type returnType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_returnType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryMethodReturn.NativeFieldInfoPtr_returnType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06003CBD RID: 15549 RVA: 0x0014E1E4 File Offset: 0x0014C3E4
		// (set) Token: 0x06003CBE RID: 15550 RVA: 0x0014E20F File Offset: 0x0014C40F
		public unsafe static Object instanceOfVoid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BinaryMethodReturn.NativeFieldInfoPtr_instanceOfVoid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinaryMethodReturn.NativeFieldInfoPtr_instanceOfVoid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040033AF RID: 13231
		private static readonly IntPtr NativeFieldInfoPtr_returnValue;

		// Token: 0x040033B0 RID: 13232
		private static readonly IntPtr NativeFieldInfoPtr_args;

		// Token: 0x040033B1 RID: 13233
		private static readonly IntPtr NativeFieldInfoPtr_callContext;

		// Token: 0x040033B2 RID: 13234
		private static readonly IntPtr NativeFieldInfoPtr_argTypes;

		// Token: 0x040033B3 RID: 13235
		private static readonly IntPtr NativeFieldInfoPtr_bArgsPrimitive;

		// Token: 0x040033B4 RID: 13236
		private static readonly IntPtr NativeFieldInfoPtr_messageEnum;

		// Token: 0x040033B5 RID: 13237
		private static readonly IntPtr NativeFieldInfoPtr_returnType;

		// Token: 0x040033B6 RID: 13238
		private static readonly IntPtr NativeFieldInfoPtr_instanceOfVoid;

		// Token: 0x040033B7 RID: 13239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040033B8 RID: 13240
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0;

		// Token: 0x040033B9 RID: 13241
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
