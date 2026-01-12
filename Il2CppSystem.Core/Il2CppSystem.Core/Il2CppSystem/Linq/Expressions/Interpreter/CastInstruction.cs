using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002ED RID: 749
	public class CastInstruction : Instruction
	{
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x000897B4 File Offset: 0x000879B4
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CastInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x00089810 File Offset: 0x00087A10
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CastInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0008986C File Offset: 0x00087A6C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870832, XrefRangeEnd = 870834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CastInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000898C4 File Offset: 0x00087AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 870877, RefRangeEnd = 870878, XrefRangeStart = 870834, XrefRangeEnd = 870877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x00089924 File Offset: 0x00087B24
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CastInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00089970 File Offset: 0x00087B70
		// Note: this type is marked as 'beforefieldinit'.
		static CastInstruction()
		{
			Il2CppClassPointerStore<CastInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "CastInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr);
			CastInstruction.NativeFieldInfoPtr_s_Boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Boolean");
			CastInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Byte");
			CastInstruction.NativeFieldInfoPtr_s_Char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Char");
			CastInstruction.NativeFieldInfoPtr_s_DateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_DateTime");
			CastInstruction.NativeFieldInfoPtr_s_Decimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Decimal");
			CastInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Double");
			CastInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Int16");
			CastInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Int32");
			CastInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Int64");
			CastInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_SByte");
			CastInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_Single");
			CastInstruction.NativeFieldInfoPtr_s_String = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_String");
			CastInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_UInt16");
			CastInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_UInt32");
			CastInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "s_UInt64");
			CastInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, 100666307);
			CastInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, 100666308);
			CastInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, 100666309);
			CastInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, 100666310);
			CastInstruction.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, 100666311);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0004AD90 File Offset: 0x00048F90
		public CastInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x00089B30 File Offset: 0x00087D30
		// (set) Token: 0x06001881 RID: 6273 RVA: 0x00089B5B File Offset: 0x00087D5B
		public unsafe static CastInstruction s_Boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x00089B70 File Offset: 0x00087D70
		// (set) Token: 0x06001883 RID: 6275 RVA: 0x00089B9B File Offset: 0x00087D9B
		public unsafe static CastInstruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x00089BB0 File Offset: 0x00087DB0
		// (set) Token: 0x06001885 RID: 6277 RVA: 0x00089BDB File Offset: 0x00087DDB
		public unsafe static CastInstruction s_Char
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Char, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Char, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x00089BF0 File Offset: 0x00087DF0
		// (set) Token: 0x06001887 RID: 6279 RVA: 0x00089C1B File Offset: 0x00087E1B
		public unsafe static CastInstruction s_DateTime
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_DateTime, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_DateTime, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x00089C30 File Offset: 0x00087E30
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x00089C5B File Offset: 0x00087E5B
		public unsafe static CastInstruction s_Decimal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Decimal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Decimal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x00089C70 File Offset: 0x00087E70
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x00089C9B File Offset: 0x00087E9B
		public unsafe static CastInstruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x00089CB0 File Offset: 0x00087EB0
		// (set) Token: 0x0600188D RID: 6285 RVA: 0x00089CDB File Offset: 0x00087EDB
		public unsafe static CastInstruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x00089CF0 File Offset: 0x00087EF0
		// (set) Token: 0x0600188F RID: 6287 RVA: 0x00089D1B File Offset: 0x00087F1B
		public unsafe static CastInstruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001890 RID: 6288 RVA: 0x00089D30 File Offset: 0x00087F30
		// (set) Token: 0x06001891 RID: 6289 RVA: 0x00089D5B File Offset: 0x00087F5B
		public unsafe static CastInstruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x00089D70 File Offset: 0x00087F70
		// (set) Token: 0x06001893 RID: 6291 RVA: 0x00089D9B File Offset: 0x00087F9B
		public unsafe static CastInstruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x00089DB0 File Offset: 0x00087FB0
		// (set) Token: 0x06001895 RID: 6293 RVA: 0x00089DDB File Offset: 0x00087FDB
		public unsafe static CastInstruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x00089DF0 File Offset: 0x00087FF0
		// (set) Token: 0x06001897 RID: 6295 RVA: 0x00089E1B File Offset: 0x0008801B
		public unsafe static CastInstruction s_String
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_String, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_String, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x00089E30 File Offset: 0x00088030
		// (set) Token: 0x06001899 RID: 6297 RVA: 0x00089E5B File Offset: 0x0008805B
		public unsafe static CastInstruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x00089E70 File Offset: 0x00088070
		// (set) Token: 0x0600189B RID: 6299 RVA: 0x00089E9B File Offset: 0x0008809B
		public unsafe static CastInstruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x00089EB0 File Offset: 0x000880B0
		// (set) Token: 0x0600189D RID: 6301 RVA: 0x00089EDB File Offset: 0x000880DB
		public unsafe static CastInstruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CastInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CastInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400108A RID: 4234
		private static readonly IntPtr NativeFieldInfoPtr_s_Boolean;

		// Token: 0x0400108B RID: 4235
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x0400108C RID: 4236
		private static readonly IntPtr NativeFieldInfoPtr_s_Char;

		// Token: 0x0400108D RID: 4237
		private static readonly IntPtr NativeFieldInfoPtr_s_DateTime;

		// Token: 0x0400108E RID: 4238
		private static readonly IntPtr NativeFieldInfoPtr_s_Decimal;

		// Token: 0x0400108F RID: 4239
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04001090 RID: 4240
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04001091 RID: 4241
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04001092 RID: 4242
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04001093 RID: 4243
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04001094 RID: 4244
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04001095 RID: 4245
		private static readonly IntPtr NativeFieldInfoPtr_s_String;

		// Token: 0x04001096 RID: 4246
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04001097 RID: 4247
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04001098 RID: 4248
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04001099 RID: 4249
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x0400109A RID: 4250
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x0400109B RID: 4251
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x0400109C RID: 4252
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x0400109D RID: 4253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x020002EE RID: 750
		public sealed class CastInstructionT<T> : CastInstruction
		{
			// Token: 0x0600189E RID: 6302 RVA: 0x00089EF0 File Offset: 0x000880F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870796, XrefRangeEnd = 870802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionT<T>.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600189F RID: 6303 RVA: 0x00089F58 File Offset: 0x00088158
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CastInstructionT()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastInstruction.CastInstructionT<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionT<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018A0 RID: 6304 RVA: 0x00089FA4 File Offset: 0x000881A4
			// Note: this type is marked as 'beforefieldinit'.
			static CastInstructionT()
			{
				Il2CppClassPointerStore<CastInstruction.CastInstructionT<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "CastInstructionT`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastInstruction.CastInstructionT<T>>.NativeClassPtr);
				CastInstruction.CastInstructionT<T>.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionT<T>>.NativeClassPtr, 100666312);
				CastInstruction.CastInstructionT<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionT<T>>.NativeClassPtr, 100666313);
			}

			// Token: 0x060018A1 RID: 6305 RVA: 0x0008A032 File Offset: 0x00088232
			public CastInstructionT(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400109E RID: 4254
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400109F RID: 4255
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002EF RID: 751
		public class CastInstructionNoT : CastInstruction
		{
			// Token: 0x060018A2 RID: 6306 RVA: 0x0008A03C File Offset: 0x0008823C
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CastInstructionNoT(Type t)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionNoT.NativeMethodInfoPtr__ctor_Protected_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060018A3 RID: 6307 RVA: 0x0008A0A0 File Offset: 0x000882A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870810, XrefRangeEnd = 870821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe static CastInstruction Create(Type t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionNoT.NativeMethodInfoPtr_Create_Public_Static_CastInstruction_Type_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CastInstruction>(intPtr3) : null;
				}
			}

			// Token: 0x060018A4 RID: 6308 RVA: 0x0008A100 File Offset: 0x00088300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870821, XrefRangeEnd = 870832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CastInstruction.CastInstructionNoT.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060018A5 RID: 6309 RVA: 0x0008A174 File Offset: 0x00088374
			[CallerCount(0)]
			public unsafe virtual void ConvertNull(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CastInstruction.CastInstructionNoT.NativeMethodInfoPtr_ConvertNull_Protected_Abstract_Virtual_New_Void_InterpretedFrame_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060018A6 RID: 6310 RVA: 0x0008A1D8 File Offset: 0x000883D8
			// Note: this type is marked as 'beforefieldinit'.
			static CastInstructionNoT()
			{
				Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CastInstruction>.NativeClassPtr, "CastInstructionNoT");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr);
				CastInstruction.CastInstructionNoT.NativeFieldInfoPtr__t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, "_t");
				CastInstruction.CastInstructionNoT.NativeMethodInfoPtr__ctor_Protected_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, 100666314);
				CastInstruction.CastInstructionNoT.NativeMethodInfoPtr_Create_Public_Static_CastInstruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, 100666315);
				CastInstruction.CastInstructionNoT.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, 100666316);
				CastInstruction.CastInstructionNoT.NativeMethodInfoPtr_ConvertNull_Protected_Abstract_Virtual_New_Void_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, 100666317);
			}

			// Token: 0x060018A7 RID: 6311 RVA: 0x0008A032 File Offset: 0x00088232
			public CastInstructionNoT(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000642 RID: 1602
			// (get) Token: 0x060018A8 RID: 6312 RVA: 0x0008A268 File Offset: 0x00088468
			// (set) Token: 0x060018A9 RID: 6313 RVA: 0x0008A29C File Offset: 0x0008849C
			public unsafe Type _t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CastInstruction.CastInstructionNoT.NativeFieldInfoPtr__t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CastInstruction.CastInstructionNoT.NativeFieldInfoPtr__t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040010A0 RID: 4256
			private static readonly IntPtr NativeFieldInfoPtr__t;

			// Token: 0x040010A1 RID: 4257
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Type_0;

			// Token: 0x040010A2 RID: 4258
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CastInstruction_Type_0;

			// Token: 0x040010A3 RID: 4259
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040010A4 RID: 4260
			private static readonly IntPtr NativeMethodInfoPtr_ConvertNull_Protected_Abstract_Virtual_New_Void_InterpretedFrame_0;

			// Token: 0x020002F0 RID: 752
			public sealed class Ref : CastInstruction.CastInstructionNoT
			{
				// Token: 0x060018AA RID: 6314 RVA: 0x0008A2C4 File Offset: 0x000884C4
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Ref(Type t)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Ref>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionNoT.Ref.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060018AB RID: 6315 RVA: 0x0008A328 File Offset: 0x00088528
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870802, XrefRangeEnd = 870804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void ConvertNull(InterpretedFrame frame)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionNoT.Ref.NativeMethodInfoPtr_ConvertNull_Protected_Virtual_Void_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060018AC RID: 6316 RVA: 0x0008A384 File Offset: 0x00088584
				// Note: this type is marked as 'beforefieldinit'.
				static Ref()
				{
					Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Ref>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, "Ref");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Ref>.NativeClassPtr);
					CastInstruction.CastInstructionNoT.Ref.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Ref>.NativeClassPtr, 100666318);
					CastInstruction.CastInstructionNoT.Ref.NativeMethodInfoPtr_ConvertNull_Protected_Virtual_Void_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Ref>.NativeClassPtr, 100666319);
				}

				// Token: 0x060018AD RID: 6317 RVA: 0x0008A3D7 File Offset: 0x000885D7
				public Ref(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040010A5 RID: 4261
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

				// Token: 0x040010A6 RID: 4262
				private static readonly IntPtr NativeMethodInfoPtr_ConvertNull_Protected_Virtual_Void_InterpretedFrame_0;
			}

			// Token: 0x020002F1 RID: 753
			public sealed class Value : CastInstruction.CastInstructionNoT
			{
				// Token: 0x060018AE RID: 6318 RVA: 0x0008A3E0 File Offset: 0x000885E0
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Value(Type t)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Value>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionNoT.Value.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060018AF RID: 6319 RVA: 0x0008A444 File Offset: 0x00088644
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870804, XrefRangeEnd = 870810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void ConvertNull(InterpretedFrame frame)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastInstruction.CastInstructionNoT.Value.NativeMethodInfoPtr_ConvertNull_Protected_Virtual_Void_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060018B0 RID: 6320 RVA: 0x0008A4A0 File Offset: 0x000886A0
				// Note: this type is marked as 'beforefieldinit'.
				static Value()
				{
					Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Value>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT>.NativeClassPtr, "Value");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Value>.NativeClassPtr);
					CastInstruction.CastInstructionNoT.Value.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Value>.NativeClassPtr, 100666320);
					CastInstruction.CastInstructionNoT.Value.NativeMethodInfoPtr_ConvertNull_Protected_Virtual_Void_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastInstruction.CastInstructionNoT.Value>.NativeClassPtr, 100666321);
				}

				// Token: 0x060018B1 RID: 6321 RVA: 0x0008A3D7 File Offset: 0x000885D7
				public Value(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040010A7 RID: 4263
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

				// Token: 0x040010A8 RID: 4264
				private static readonly IntPtr NativeMethodInfoPtr_ConvertNull_Protected_Virtual_Void_InterpretedFrame_0;
			}
		}
	}
}
