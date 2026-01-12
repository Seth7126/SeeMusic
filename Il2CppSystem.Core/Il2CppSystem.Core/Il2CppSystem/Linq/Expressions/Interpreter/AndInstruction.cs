using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000145 RID: 325
	public class AndInstruction : Instruction
	{
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x0004C264 File Offset: 0x0004A464
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AndInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x0004C2C0 File Offset: 0x0004A4C0
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AndInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x0004C31C File Offset: 0x0004A51C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861016, XrefRangeEnd = 861018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AndInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0004C374 File Offset: 0x0004A574
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0004C3C0 File Offset: 0x0004A5C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 861043, RefRangeEnd = 861045, XrefRangeStart = 861018, XrefRangeEnd = 861043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0004C420 File Offset: 0x0004A620
		// Note: this type is marked as 'beforefieldinit'.
		static AndInstruction()
		{
			Il2CppClassPointerStore<AndInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "AndInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr);
			AndInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_SByte");
			AndInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_Int16");
			AndInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_Int32");
			AndInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_Int64");
			AndInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_Byte");
			AndInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_UInt16");
			AndInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_UInt32");
			AndInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_UInt64");
			AndInstruction.NativeFieldInfoPtr_s_Boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "s_Boolean");
			AndInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, 100664925);
			AndInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, 100664926);
			AndInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, 100664927);
			AndInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, 100664928);
			AndInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, 100664929);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0004AD90 File Offset: 0x00048F90
		public AndInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x0004C568 File Offset: 0x0004A768
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0004C593 File Offset: 0x0004A793
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0004C5A8 File Offset: 0x0004A7A8
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0004C5D3 File Offset: 0x0004A7D3
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0004C5E8 File Offset: 0x0004A7E8
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0004C613 File Offset: 0x0004A813
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0004C628 File Offset: 0x0004A828
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0004C653 File Offset: 0x0004A853
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0004C668 File Offset: 0x0004A868
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x0004C693 File Offset: 0x0004A893
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0004C6A8 File Offset: 0x0004A8A8
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0004C6D3 File Offset: 0x0004A8D3
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0004C6E8 File Offset: 0x0004A8E8
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x0004C713 File Offset: 0x0004A913
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0004C728 File Offset: 0x0004A928
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x0004C753 File Offset: 0x0004A953
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0004C768 File Offset: 0x0004A968
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x0004C793 File Offset: 0x0004A993
		public unsafe static Instruction s_Boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndInstruction.NativeFieldInfoPtr_s_Boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndInstruction.NativeFieldInfoPtr_s_Boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeFieldInfoPtr_s_Boolean;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x02000146 RID: 326
		public sealed class AndSByte : AndInstruction
		{
			// Token: 0x06000C5A RID: 3162 RVA: 0x0004C7A8 File Offset: 0x0004A9A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860937, XrefRangeEnd = 860945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C5B RID: 3163 RVA: 0x0004C810 File Offset: 0x0004AA10
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndSByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndSByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndSByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C5C RID: 3164 RVA: 0x0004C85C File Offset: 0x0004AA5C
			// Note: this type is marked as 'beforefieldinit'.
			static AndSByte()
			{
				Il2CppClassPointerStore<AndInstruction.AndSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndSByte>.NativeClassPtr);
				AndInstruction.AndSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndSByte>.NativeClassPtr, 100664930);
				AndInstruction.AndSByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndSByte>.NativeClassPtr, 100664931);
			}

			// Token: 0x06000C5D RID: 3165 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400090B RID: 2315
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400090C RID: 2316
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000147 RID: 327
		public sealed class AndInt16 : AndInstruction
		{
			// Token: 0x06000C5E RID: 3166 RVA: 0x0004C8B8 File Offset: 0x0004AAB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860945, XrefRangeEnd = 860953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C5F RID: 3167 RVA: 0x0004C920 File Offset: 0x0004AB20
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C60 RID: 3168 RVA: 0x0004C96C File Offset: 0x0004AB6C
			// Note: this type is marked as 'beforefieldinit'.
			static AndInt16()
			{
				Il2CppClassPointerStore<AndInstruction.AndInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndInt16>.NativeClassPtr);
				AndInstruction.AndInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndInt16>.NativeClassPtr, 100664932);
				AndInstruction.AndInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndInt16>.NativeClassPtr, 100664933);
			}

			// Token: 0x06000C61 RID: 3169 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400090D RID: 2317
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400090E RID: 2318
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000148 RID: 328
		public sealed class AndInt32 : AndInstruction
		{
			// Token: 0x06000C62 RID: 3170 RVA: 0x0004C9C0 File Offset: 0x0004ABC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860953, XrefRangeEnd = 860961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C63 RID: 3171 RVA: 0x0004CA28 File Offset: 0x0004AC28
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C64 RID: 3172 RVA: 0x0004CA74 File Offset: 0x0004AC74
			// Note: this type is marked as 'beforefieldinit'.
			static AndInt32()
			{
				Il2CppClassPointerStore<AndInstruction.AndInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndInt32>.NativeClassPtr);
				AndInstruction.AndInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndInt32>.NativeClassPtr, 100664934);
				AndInstruction.AndInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndInt32>.NativeClassPtr, 100664935);
			}

			// Token: 0x06000C65 RID: 3173 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400090F RID: 2319
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000910 RID: 2320
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000149 RID: 329
		public sealed class AndInt64 : AndInstruction
		{
			// Token: 0x06000C66 RID: 3174 RVA: 0x0004CAC8 File Offset: 0x0004ACC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860961, XrefRangeEnd = 860971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C67 RID: 3175 RVA: 0x0004CB30 File Offset: 0x0004AD30
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C68 RID: 3176 RVA: 0x0004CB7C File Offset: 0x0004AD7C
			// Note: this type is marked as 'beforefieldinit'.
			static AndInt64()
			{
				Il2CppClassPointerStore<AndInstruction.AndInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndInt64>.NativeClassPtr);
				AndInstruction.AndInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndInt64>.NativeClassPtr, 100664936);
				AndInstruction.AndInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndInt64>.NativeClassPtr, 100664937);
			}

			// Token: 0x06000C69 RID: 3177 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000911 RID: 2321
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000912 RID: 2322
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200014A RID: 330
		public sealed class AndByte : AndInstruction
		{
			// Token: 0x06000C6A RID: 3178 RVA: 0x0004CBD0 File Offset: 0x0004ADD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860971, XrefRangeEnd = 860979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C6B RID: 3179 RVA: 0x0004CC38 File Offset: 0x0004AE38
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C6C RID: 3180 RVA: 0x0004CC84 File Offset: 0x0004AE84
			// Note: this type is marked as 'beforefieldinit'.
			static AndByte()
			{
				Il2CppClassPointerStore<AndInstruction.AndByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndByte>.NativeClassPtr);
				AndInstruction.AndByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndByte>.NativeClassPtr, 100664938);
				AndInstruction.AndByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndByte>.NativeClassPtr, 100664939);
			}

			// Token: 0x06000C6D RID: 3181 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000913 RID: 2323
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000914 RID: 2324
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200014B RID: 331
		public sealed class AndUInt16 : AndInstruction
		{
			// Token: 0x06000C6E RID: 3182 RVA: 0x0004CCD8 File Offset: 0x0004AED8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860979, XrefRangeEnd = 860987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C6F RID: 3183 RVA: 0x0004CD40 File Offset: 0x0004AF40
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C70 RID: 3184 RVA: 0x0004CD8C File Offset: 0x0004AF8C
			// Note: this type is marked as 'beforefieldinit'.
			static AndUInt16()
			{
				Il2CppClassPointerStore<AndInstruction.AndUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndUInt16>.NativeClassPtr);
				AndInstruction.AndUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndUInt16>.NativeClassPtr, 100664940);
				AndInstruction.AndUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndUInt16>.NativeClassPtr, 100664941);
			}

			// Token: 0x06000C71 RID: 3185 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000915 RID: 2325
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000916 RID: 2326
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200014C RID: 332
		public sealed class AndUInt32 : AndInstruction
		{
			// Token: 0x06000C72 RID: 3186 RVA: 0x0004CDE0 File Offset: 0x0004AFE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860987, XrefRangeEnd = 860997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C73 RID: 3187 RVA: 0x0004CE48 File Offset: 0x0004B048
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C74 RID: 3188 RVA: 0x0004CE94 File Offset: 0x0004B094
			// Note: this type is marked as 'beforefieldinit'.
			static AndUInt32()
			{
				Il2CppClassPointerStore<AndInstruction.AndUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndUInt32>.NativeClassPtr);
				AndInstruction.AndUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndUInt32>.NativeClassPtr, 100664942);
				AndInstruction.AndUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndUInt32>.NativeClassPtr, 100664943);
			}

			// Token: 0x06000C75 RID: 3189 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000917 RID: 2327
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000918 RID: 2328
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200014D RID: 333
		public sealed class AndUInt64 : AndInstruction
		{
			// Token: 0x06000C76 RID: 3190 RVA: 0x0004CEE8 File Offset: 0x0004B0E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860997, XrefRangeEnd = 861007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C77 RID: 3191 RVA: 0x0004CF50 File Offset: 0x0004B150
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C78 RID: 3192 RVA: 0x0004CF9C File Offset: 0x0004B19C
			// Note: this type is marked as 'beforefieldinit'.
			static AndUInt64()
			{
				Il2CppClassPointerStore<AndInstruction.AndUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndUInt64>.NativeClassPtr);
				AndInstruction.AndUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndUInt64>.NativeClassPtr, 100664944);
				AndInstruction.AndUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndUInt64>.NativeClassPtr, 100664945);
			}

			// Token: 0x06000C79 RID: 3193 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000919 RID: 2329
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400091A RID: 2330
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200014E RID: 334
		public sealed class AndBoolean : AndInstruction
		{
			// Token: 0x06000C7A RID: 3194 RVA: 0x0004CFF0 File Offset: 0x0004B1F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861007, XrefRangeEnd = 861016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C7B RID: 3195 RVA: 0x0004D058 File Offset: 0x0004B258
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AndBoolean()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndInstruction.AndBoolean>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndInstruction.AndBoolean.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C7C RID: 3196 RVA: 0x0004D0A4 File Offset: 0x0004B2A4
			// Note: this type is marked as 'beforefieldinit'.
			static AndBoolean()
			{
				Il2CppClassPointerStore<AndInstruction.AndBoolean>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AndInstruction>.NativeClassPtr, "AndBoolean");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndInstruction.AndBoolean>.NativeClassPtr);
				AndInstruction.AndBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndBoolean>.NativeClassPtr, 100664946);
				AndInstruction.AndBoolean.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndInstruction.AndBoolean>.NativeClassPtr, 100664947);
			}

			// Token: 0x06000C7D RID: 3197 RVA: 0x0004C8AF File Offset: 0x0004AAAF
			public AndBoolean(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400091B RID: 2331
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400091C RID: 2332
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
