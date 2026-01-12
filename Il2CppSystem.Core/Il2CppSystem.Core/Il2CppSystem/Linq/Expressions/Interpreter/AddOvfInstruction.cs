using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200013E RID: 318
	public class AddOvfInstruction : Instruction
	{
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0004B7E4 File Offset: 0x000499E4
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AddOvfInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0004B840 File Offset: 0x00049A40
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AddOvfInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x0004B89C File Offset: 0x00049A9C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860911, XrefRangeEnd = 860913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AddOvfInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0004B8F4 File Offset: 0x00049AF4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AddOvfInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0004B940 File Offset: 0x00049B40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 860935, RefRangeEnd = 860937, XrefRangeStart = 860913, XrefRangeEnd = 860935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0004B9A0 File Offset: 0x00049BA0
		// Note: this type is marked as 'beforefieldinit'.
		static AddOvfInstruction()
		{
			Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "AddOvfInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr);
			AddOvfInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "s_Int16");
			AddOvfInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "s_Int32");
			AddOvfInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "s_Int64");
			AddOvfInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "s_UInt16");
			AddOvfInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "s_UInt32");
			AddOvfInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "s_UInt64");
			AddOvfInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, 100664908);
			AddOvfInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, 100664909);
			AddOvfInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, 100664910);
			AddOvfInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, 100664911);
			AddOvfInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, 100664912);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0004AD90 File Offset: 0x00048F90
		public AddOvfInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0004BAAC File Offset: 0x00049CAC
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x0004BAD7 File Offset: 0x00049CD7
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AddOvfInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AddOvfInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0004BAEC File Offset: 0x00049CEC
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0004BB17 File Offset: 0x00049D17
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AddOvfInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AddOvfInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0004BB2C File Offset: 0x00049D2C
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x0004BB57 File Offset: 0x00049D57
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AddOvfInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AddOvfInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0004BB6C File Offset: 0x00049D6C
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x0004BB97 File Offset: 0x00049D97
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AddOvfInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AddOvfInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0004BBAC File Offset: 0x00049DAC
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x0004BBD7 File Offset: 0x00049DD7
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AddOvfInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AddOvfInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0004BBEC File Offset: 0x00049DEC
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0004BC17 File Offset: 0x00049E17
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AddOvfInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AddOvfInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x0200013F RID: 319
		public sealed class AddOvfInt16 : AddOvfInstruction
		{
			// Token: 0x06000C29 RID: 3113 RVA: 0x0004BC2C File Offset: 0x00049E2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860893, XrefRangeEnd = 860896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C2A RID: 3114 RVA: 0x0004BC94 File Offset: 0x00049E94
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddOvfInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C2B RID: 3115 RVA: 0x0004BCE0 File Offset: 0x00049EE0
			// Note: this type is marked as 'beforefieldinit'.
			static AddOvfInt16()
			{
				Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "AddOvfInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt16>.NativeClassPtr);
				AddOvfInstruction.AddOvfInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt16>.NativeClassPtr, 100664913);
				AddOvfInstruction.AddOvfInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt16>.NativeClassPtr, 100664914);
			}

			// Token: 0x06000C2C RID: 3116 RVA: 0x0004BD33 File Offset: 0x00049F33
			public AddOvfInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040008F1 RID: 2289
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040008F2 RID: 2290
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000140 RID: 320
		public sealed class AddOvfInt32 : AddOvfInstruction
		{
			// Token: 0x06000C2D RID: 3117 RVA: 0x0004BD3C File Offset: 0x00049F3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860896, XrefRangeEnd = 860899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C2E RID: 3118 RVA: 0x0004BDA4 File Offset: 0x00049FA4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddOvfInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C2F RID: 3119 RVA: 0x0004BDF0 File Offset: 0x00049FF0
			// Note: this type is marked as 'beforefieldinit'.
			static AddOvfInt32()
			{
				Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "AddOvfInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt32>.NativeClassPtr);
				AddOvfInstruction.AddOvfInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt32>.NativeClassPtr, 100664915);
				AddOvfInstruction.AddOvfInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt32>.NativeClassPtr, 100664916);
			}

			// Token: 0x06000C30 RID: 3120 RVA: 0x0004BD33 File Offset: 0x00049F33
			public AddOvfInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040008F3 RID: 2291
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040008F4 RID: 2292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000141 RID: 321
		public sealed class AddOvfInt64 : AddOvfInstruction
		{
			// Token: 0x06000C31 RID: 3121 RVA: 0x0004BE44 File Offset: 0x0004A044
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860899, XrefRangeEnd = 860902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C32 RID: 3122 RVA: 0x0004BEAC File Offset: 0x0004A0AC
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddOvfInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C33 RID: 3123 RVA: 0x0004BEF8 File Offset: 0x0004A0F8
			// Note: this type is marked as 'beforefieldinit'.
			static AddOvfInt64()
			{
				Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "AddOvfInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt64>.NativeClassPtr);
				AddOvfInstruction.AddOvfInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt64>.NativeClassPtr, 100664917);
				AddOvfInstruction.AddOvfInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfInt64>.NativeClassPtr, 100664918);
			}

			// Token: 0x06000C34 RID: 3124 RVA: 0x0004BD33 File Offset: 0x00049F33
			public AddOvfInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040008F5 RID: 2293
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040008F6 RID: 2294
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000142 RID: 322
		public sealed class AddOvfUInt16 : AddOvfInstruction
		{
			// Token: 0x06000C35 RID: 3125 RVA: 0x0004BF4C File Offset: 0x0004A14C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860902, XrefRangeEnd = 860905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C36 RID: 3126 RVA: 0x0004BFB4 File Offset: 0x0004A1B4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddOvfUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C37 RID: 3127 RVA: 0x0004C000 File Offset: 0x0004A200
			// Note: this type is marked as 'beforefieldinit'.
			static AddOvfUInt16()
			{
				Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "AddOvfUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt16>.NativeClassPtr);
				AddOvfInstruction.AddOvfUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt16>.NativeClassPtr, 100664919);
				AddOvfInstruction.AddOvfUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt16>.NativeClassPtr, 100664920);
			}

			// Token: 0x06000C38 RID: 3128 RVA: 0x0004BD33 File Offset: 0x00049F33
			public AddOvfUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040008F7 RID: 2295
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040008F8 RID: 2296
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000143 RID: 323
		public sealed class AddOvfUInt32 : AddOvfInstruction
		{
			// Token: 0x06000C39 RID: 3129 RVA: 0x0004C054 File Offset: 0x0004A254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860905, XrefRangeEnd = 860908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C3A RID: 3130 RVA: 0x0004C0BC File Offset: 0x0004A2BC
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddOvfUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C3B RID: 3131 RVA: 0x0004C108 File Offset: 0x0004A308
			// Note: this type is marked as 'beforefieldinit'.
			static AddOvfUInt32()
			{
				Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "AddOvfUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt32>.NativeClassPtr);
				AddOvfInstruction.AddOvfUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt32>.NativeClassPtr, 100664921);
				AddOvfInstruction.AddOvfUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt32>.NativeClassPtr, 100664922);
			}

			// Token: 0x06000C3C RID: 3132 RVA: 0x0004BD33 File Offset: 0x00049F33
			public AddOvfUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040008F9 RID: 2297
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040008FA RID: 2298
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000144 RID: 324
		public sealed class AddOvfUInt64 : AddOvfInstruction
		{
			// Token: 0x06000C3D RID: 3133 RVA: 0x0004C15C File Offset: 0x0004A35C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860908, XrefRangeEnd = 860911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C3E RID: 3134 RVA: 0x0004C1C4 File Offset: 0x0004A3C4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddOvfUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddOvfInstruction.AddOvfUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C3F RID: 3135 RVA: 0x0004C210 File Offset: 0x0004A410
			// Note: this type is marked as 'beforefieldinit'.
			static AddOvfUInt64()
			{
				Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AddOvfInstruction>.NativeClassPtr, "AddOvfUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt64>.NativeClassPtr);
				AddOvfInstruction.AddOvfUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt64>.NativeClassPtr, 100664923);
				AddOvfInstruction.AddOvfUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddOvfInstruction.AddOvfUInt64>.NativeClassPtr, 100664924);
			}

			// Token: 0x06000C40 RID: 3136 RVA: 0x0004BD33 File Offset: 0x00049F33
			public AddOvfUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040008FB RID: 2299
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x040008FC RID: 2300
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
