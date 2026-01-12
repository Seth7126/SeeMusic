using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200020A RID: 522
	public sealed class GL : Object
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x000221E8 File Offset: 0x000203E8
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 762695, RefRangeEnd = 762713, XrefRangeStart = 762693, XrefRangeEnd = 762695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Vertex3(float x, float y, float z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Vertex3_Public_Static_Void_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00022254 File Offset: 0x00020454
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 762715, RefRangeEnd = 762719, XrefRangeStart = 762713, XrefRangeEnd = 762715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TexCoord3(float x, float y, float z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_TexCoord3_Public_Static_Void_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000222C0 File Offset: 0x000204C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 762721, RefRangeEnd = 762725, XrefRangeStart = 762719, XrefRangeEnd = 762721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TexCoord2(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_TexCoord2_Public_Static_Void_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00022318 File Offset: 0x00020518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762725, XrefRangeEnd = 762727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MultiTexCoord3(int unit, float x, float y, float z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unit;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_MultiTexCoord3_Public_Static_Void_Int32_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00022398 File Offset: 0x00020598
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 762729, RefRangeEnd = 762737, XrefRangeStart = 762727, XrefRangeEnd = 762729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MultiTexCoord2(int unit, float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unit;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_MultiTexCoord2_Public_Static_Void_Int32_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00022404 File Offset: 0x00020604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762737, XrefRangeEnd = 762739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ImmediateColor(float r, float g, float b, float a)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref g;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_ImmediateColor_Private_Static_Void_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00022484 File Offset: 0x00020684
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762741, RefRangeEnd = 762746, XrefRangeStart = 762739, XrefRangeEnd = 762741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Color(Color c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Color_Public_Static_Void_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000224CC File Offset: 0x000206CC
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x00022510 File Offset: 0x00020710
		public unsafe static bool wireframe
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 762748, RefRangeEnd = 762753, XrefRangeStart = 762746, XrefRangeEnd = 762748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_get_wireframe_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 762755, RefRangeEnd = 762760, XrefRangeStart = 762753, XrefRangeEnd = 762755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_set_wireframe_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00022558 File Offset: 0x00020758
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x0002259C File Offset: 0x0002079C
		public unsafe static bool sRGBWrite
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 762762, RefRangeEnd = 762764, XrefRangeStart = 762760, XrefRangeEnd = 762762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_get_sRGBWrite_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 762766, RefRangeEnd = 762770, XrefRangeStart = 762764, XrefRangeEnd = 762766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_set_sRGBWrite_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000225E4 File Offset: 0x000207E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762770, XrefRangeEnd = 762772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetViewMatrix(Matrix4x4 m)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref m;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_SetViewMatrix_Private_Static_Void_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x000231F4 File Offset: 0x000213F4
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x0002262C File Offset: 0x0002082C
		public unsafe static Matrix4x4 modelview
		{
			get
			{
				return GL.GetWorldViewMatrix();
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 762774, RefRangeEnd = 762778, XrefRangeStart = 762772, XrefRangeEnd = 762774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_set_modelview_Public_Static_set_Void_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00022674 File Offset: 0x00020874
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 762780, RefRangeEnd = 762787, XrefRangeStart = 762778, XrefRangeEnd = 762780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushMatrix()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_PushMatrix_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000226A8 File Offset: 0x000208A8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 762789, RefRangeEnd = 762796, XrefRangeStart = 762787, XrefRangeEnd = 762789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopMatrix()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_PopMatrix_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x000226DC File Offset: 0x000208DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 762798, RefRangeEnd = 762801, XrefRangeStart = 762796, XrefRangeEnd = 762798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadOrtho()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_LoadOrtho_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00022710 File Offset: 0x00020910
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 762803, RefRangeEnd = 762805, XrefRangeStart = 762801, XrefRangeEnd = 762803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadProjectionMatrix(Matrix4x4 mat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mat;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_LoadProjectionMatrix_Public_Static_Void_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00022758 File Offset: 0x00020958
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 762807, RefRangeEnd = 762811, XrefRangeStart = 762805, XrefRangeEnd = 762807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvalidateState()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_InvalidateState_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002278C File Offset: 0x0002098C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 762813, RefRangeEnd = 762827, XrefRangeStart = 762811, XrefRangeEnd = 762813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 proj, bool renderIntoTexture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref proj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderIntoTexture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_GetGPUProjectionMatrix_Public_Static_Matrix4x4_Matrix4x4_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x000227F4 File Offset: 0x000209F4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762829, RefRangeEnd = 762834, XrefRangeStart = 762827, XrefRangeEnd = 762829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GLLoadPixelMatrixScript(float left, float right, float bottom, float top)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottom;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_GLLoadPixelMatrixScript_Private_Static_Void_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00022874 File Offset: 0x00020A74
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762829, RefRangeEnd = 762834, XrefRangeStart = 762829, XrefRangeEnd = 762834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadPixelMatrix(float left, float right, float bottom, float top)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottom;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_LoadPixelMatrix_Public_Static_Void_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x000228F4 File Offset: 0x00020AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762834, XrefRangeEnd = 762836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GLIssuePluginEvent(IntPtr callback, int eventID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref callback;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_GLIssuePluginEvent_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002294C File Offset: 0x00020B4C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 762849, RefRangeEnd = 762883, XrefRangeStart = 762836, XrefRangeEnd = 762849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IssuePluginEvent(IntPtr callback, int eventID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref callback;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_IssuePluginEvent_Public_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000229A4 File Offset: 0x00020BA4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762885, RefRangeEnd = 762890, XrefRangeStart = 762883, XrefRangeEnd = 762885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Begin(int mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Begin_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000229EC File Offset: 0x00020BEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762892, RefRangeEnd = 762897, XrefRangeStart = 762890, XrefRangeEnd = 762892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void End()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_End_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00022A20 File Offset: 0x00020C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762897, XrefRangeEnd = 762899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GLClear(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backgroundColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_GLClear_Private_Static_Void_Boolean_Boolean_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00022AA0 File Offset: 0x00020CA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762901, RefRangeEnd = 762902, XrefRangeStart = 762899, XrefRangeEnd = 762901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backgroundColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Clear_Public_Static_Void_Boolean_Boolean_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00022B20 File Offset: 0x00020D20
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 762904, RefRangeEnd = 762917, XrefRangeStart = 762902, XrefRangeEnd = 762904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Clear(bool clearDepth, bool clearColor, Color backgroundColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backgroundColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Clear_Public_Static_Void_Boolean_Boolean_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00022B8C File Offset: 0x00020D8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 762919, RefRangeEnd = 762921, XrefRangeStart = 762917, XrefRangeEnd = 762919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Viewport(Rect pixelRect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pixelRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Viewport_Public_Static_Void_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00022BD4 File Offset: 0x00020DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762921, XrefRangeEnd = 762923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetViewMatrix_Injected(ref Matrix4x4 m)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &m;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_SetViewMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00022C1C File Offset: 0x00020E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762923, XrefRangeEnd = 762925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadProjectionMatrix_Injected(ref Matrix4x4 mat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &mat;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_LoadProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00022C64 File Offset: 0x00020E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762925, XrefRangeEnd = 762927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetGPUProjectionMatrix_Injected(ref Matrix4x4 proj, bool renderIntoTexture, out Matrix4x4 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &proj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderIntoTexture;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_GetGPUProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_Boolean_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00022CD4 File Offset: 0x00020ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762927, XrefRangeEnd = 762929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GLClear_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &backgroundColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_GLClear_Injected_Private_Static_Void_Boolean_Boolean_byref_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00022D54 File Offset: 0x00020F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762929, XrefRangeEnd = 762931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Viewport_Injected(ref Rect pixelRect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pixelRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GL.NativeMethodInfoPtr_Viewport_Injected_Private_Static_Void_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00022D9C File Offset: 0x00020F9C
		// Note: this type is marked as 'beforefieldinit'.
		static GL()
		{
			Il2CppClassPointerStore<GL>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "GL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GL>.NativeClassPtr);
			GL.NativeMethodInfoPtr_Vertex3_Public_Static_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664017);
			GL.NativeMethodInfoPtr_TexCoord3_Public_Static_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664018);
			GL.NativeMethodInfoPtr_TexCoord2_Public_Static_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664019);
			GL.NativeMethodInfoPtr_MultiTexCoord3_Public_Static_Void_Int32_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664020);
			GL.NativeMethodInfoPtr_MultiTexCoord2_Public_Static_Void_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664021);
			GL.NativeMethodInfoPtr_ImmediateColor_Private_Static_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664022);
			GL.NativeMethodInfoPtr_Color_Public_Static_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664023);
			GL.NativeMethodInfoPtr_get_wireframe_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664024);
			GL.NativeMethodInfoPtr_set_wireframe_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664025);
			GL.NativeMethodInfoPtr_get_sRGBWrite_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664026);
			GL.NativeMethodInfoPtr_set_sRGBWrite_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664027);
			GL.NativeMethodInfoPtr_SetViewMatrix_Private_Static_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664028);
			GL.NativeMethodInfoPtr_set_modelview_Public_Static_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664029);
			GL.NativeMethodInfoPtr_PushMatrix_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664030);
			GL.NativeMethodInfoPtr_PopMatrix_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664031);
			GL.NativeMethodInfoPtr_LoadOrtho_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664032);
			GL.NativeMethodInfoPtr_LoadProjectionMatrix_Public_Static_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664033);
			GL.NativeMethodInfoPtr_InvalidateState_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664034);
			GL.NativeMethodInfoPtr_GetGPUProjectionMatrix_Public_Static_Matrix4x4_Matrix4x4_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664035);
			GL.NativeMethodInfoPtr_GLLoadPixelMatrixScript_Private_Static_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664036);
			GL.NativeMethodInfoPtr_LoadPixelMatrix_Public_Static_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664037);
			GL.NativeMethodInfoPtr_GLIssuePluginEvent_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664038);
			GL.NativeMethodInfoPtr_IssuePluginEvent_Public_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664039);
			GL.NativeMethodInfoPtr_Begin_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664040);
			GL.NativeMethodInfoPtr_End_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664041);
			GL.NativeMethodInfoPtr_GLClear_Private_Static_Void_Boolean_Boolean_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664042);
			GL.NativeMethodInfoPtr_Clear_Public_Static_Void_Boolean_Boolean_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664043);
			GL.NativeMethodInfoPtr_Clear_Public_Static_Void_Boolean_Boolean_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664044);
			GL.NativeMethodInfoPtr_Viewport_Public_Static_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664045);
			GL.NativeMethodInfoPtr_SetViewMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664046);
			GL.NativeMethodInfoPtr_LoadProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664047);
			GL.NativeMethodInfoPtr_GetGPUProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_Boolean_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664048);
			GL.NativeMethodInfoPtr_GLClear_Injected_Private_Static_Void_Boolean_Boolean_byref_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664049);
			GL.NativeMethodInfoPtr_Viewport_Injected_Private_Static_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GL>.NativeClassPtr, 100664050);
			GL.VerticesDelegateField = IL2CPP.ResolveICall<GL.VerticesDelegate>("UnityEngine.GL::Vertices");
			GL.get_invertCullingDelegateField = IL2CPP.ResolveICall<GL.get_invertCullingDelegate>("UnityEngine.GL::get_invertCulling");
			GL.set_invertCullingDelegateField = IL2CPP.ResolveICall<GL.set_invertCullingDelegate>("UnityEngine.GL::set_invertCulling");
			GL.FlushDelegateField = IL2CPP.ResolveICall<GL.FlushDelegate>("UnityEngine.GL::Flush");
			GL.RenderTargetBarrierDelegateField = IL2CPP.ResolveICall<GL.RenderTargetBarrierDelegate>("UnityEngine.GL::RenderTargetBarrier");
			GL.IssuePluginEventDelegateField = IL2CPP.ResolveICall<GL.IssuePluginEventDelegate>("UnityEngine.GL::IssuePluginEvent");
			GL.SetRevertBackfacingDelegateField = IL2CPP.ResolveICall<GL.SetRevertBackfacingDelegate>("UnityEngine.GL::SetRevertBackfacing");
			GL.LoadIdentityDelegateField = IL2CPP.ResolveICall<GL.LoadIdentityDelegate>("UnityEngine.GL::LoadIdentity");
			GL.LoadPixelMatrixDelegateField = IL2CPP.ResolveICall<GL.LoadPixelMatrixDelegate>("UnityEngine.GL::LoadPixelMatrix");
			GL.ClearWithSkyboxDelegateField = IL2CPP.ResolveICall<GL.ClearWithSkyboxDelegate>("UnityEngine.GL::ClearWithSkybox");
			GL.GetWorldViewMatrix_InjectedDelegateField = IL2CPP.ResolveICall<GL.GetWorldViewMatrix_InjectedDelegate>("UnityEngine.GL::GetWorldViewMatrix_Injected");
			GL.MultMatrix_InjectedDelegateField = IL2CPP.ResolveICall<GL.MultMatrix_InjectedDelegate>("UnityEngine.GL::MultMatrix_Injected");
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x000039F2 File Offset: 0x00001BF2
		public GL(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00023128 File Offset: 0x00021328
		public static void Vertex(Vector3 v)
		{
			GL.Vertex3(v.x, v.y, v.z);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00023143 File Offset: 0x00021343
		public unsafe static void Vertices(Vector3* v, Vector3* coords, Vector4* colors, int length)
		{
			GL.VerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(v), IL2CPP.Il2CppObjectBaseToPtr(coords), IL2CPP.Il2CppObjectBaseToPtr(colors), length);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002316E File Offset: 0x0002136E
		public static void TexCoord(Vector3 v)
		{
			GL.TexCoord3(v.x, v.y, v.z);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00023189 File Offset: 0x00021389
		public static void MultiTexCoord(int unit, Vector3 v)
		{
			GL.MultiTexCoord3(unit, v.x, v.y, v.z);
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x000231A5 File Offset: 0x000213A5
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x000231B1 File Offset: 0x000213B1
		public static bool invertCulling
		{
			get
			{
				return GL.get_invertCullingDelegateField();
			}
			set
			{
				GL.set_invertCullingDelegateField(value);
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x000231C1 File Offset: 0x000213C1
		public static void Flush()
		{
			GL.FlushDelegateField();
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000231CD File Offset: 0x000213CD
		public static void RenderTargetBarrier()
		{
			GL.RenderTargetBarrierDelegateField();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000231DC File Offset: 0x000213DC
		public static Matrix4x4 GetWorldViewMatrix()
		{
			Matrix4x4 matrix4x;
			GL.GetWorldViewMatrix_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0002320B File Offset: 0x0002140B
		public static void MultMatrix(Matrix4x4 m)
		{
			GL.MultMatrix_Injected(ref m);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00023214 File Offset: 0x00021414
		public static void IssuePluginEvent(int eventID)
		{
			GL.IssuePluginEventDelegateField(eventID);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00023224 File Offset: 0x00021424
		public static void SetRevertBackfacing(bool revertBackFaces)
		{
			GL.SetRevertBackfacingDelegateField(revertBackFaces);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00023234 File Offset: 0x00021434
		public static void LoadIdentity()
		{
			GL.LoadIdentityDelegateField();
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00023240 File Offset: 0x00021440
		public static void LoadPixelMatrix()
		{
			GL.LoadPixelMatrixDelegateField();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0002324C File Offset: 0x0002144C
		public static void ClearWithSkybox(bool clearDepth, Camera camera)
		{
			GL.ClearWithSkyboxDelegateField(clearDepth, IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00023265 File Offset: 0x00021465
		public static void GetWorldViewMatrix_Injected(out Matrix4x4 ret)
		{
			GL.GetWorldViewMatrix_InjectedDelegateField(out ret);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00023275 File Offset: 0x00021475
		public static void MultMatrix_Injected(ref Matrix4x4 m)
		{
			GL.MultMatrix_InjectedDelegateField(ref m);
		}

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeMethodInfoPtr_Vertex3_Public_Static_Void_Single_Single_Single_0;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeMethodInfoPtr_TexCoord3_Public_Static_Void_Single_Single_Single_0;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeMethodInfoPtr_TexCoord2_Public_Static_Void_Single_Single_0;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeMethodInfoPtr_MultiTexCoord3_Public_Static_Void_Int32_Single_Single_Single_0;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeMethodInfoPtr_MultiTexCoord2_Public_Static_Void_Int32_Single_Single_0;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeMethodInfoPtr_ImmediateColor_Private_Static_Void_Single_Single_Single_Single_0;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeMethodInfoPtr_Color_Public_Static_Void_Color_0;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeMethodInfoPtr_get_wireframe_Public_Static_get_Boolean_0;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeMethodInfoPtr_set_wireframe_Public_Static_set_Void_Boolean_0;

		// Token: 0x0400064F RID: 1615
		private static readonly IntPtr NativeMethodInfoPtr_get_sRGBWrite_Public_Static_get_Boolean_0;

		// Token: 0x04000650 RID: 1616
		private static readonly IntPtr NativeMethodInfoPtr_set_sRGBWrite_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeMethodInfoPtr_SetViewMatrix_Private_Static_Void_Matrix4x4_0;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeMethodInfoPtr_set_modelview_Public_Static_set_Void_Matrix4x4_0;

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeMethodInfoPtr_PushMatrix_Public_Static_Void_0;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeMethodInfoPtr_PopMatrix_Public_Static_Void_0;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeMethodInfoPtr_LoadOrtho_Public_Static_Void_0;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeMethodInfoPtr_LoadProjectionMatrix_Public_Static_Void_Matrix4x4_0;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeMethodInfoPtr_InvalidateState_Public_Static_Void_0;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeMethodInfoPtr_GetGPUProjectionMatrix_Public_Static_Matrix4x4_Matrix4x4_Boolean_0;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeMethodInfoPtr_GLLoadPixelMatrixScript_Private_Static_Void_Single_Single_Single_Single_0;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeMethodInfoPtr_LoadPixelMatrix_Public_Static_Void_Single_Single_Single_Single_0;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeMethodInfoPtr_GLIssuePluginEvent_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeMethodInfoPtr_IssuePluginEvent_Public_Static_Void_IntPtr_Int32_0;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Public_Static_Void_Int32_0;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeMethodInfoPtr_End_Public_Static_Void_0;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeMethodInfoPtr_GLClear_Private_Static_Void_Boolean_Boolean_Color_Single_0;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Static_Void_Boolean_Boolean_Color_Single_0;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Static_Void_Boolean_Boolean_Color_0;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeMethodInfoPtr_Viewport_Public_Static_Void_Rect_0;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeMethodInfoPtr_SetViewMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeMethodInfoPtr_LoadProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_GetGPUProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_Boolean_byref_Matrix4x4_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_GLClear_Injected_Private_Static_Void_Boolean_Boolean_byref_Color_Single_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_Viewport_Injected_Private_Static_Void_byref_Rect_0;

		// Token: 0x04000668 RID: 1640
		private static readonly GL.VerticesDelegate VerticesDelegateField;

		// Token: 0x04000669 RID: 1641
		private static readonly GL.get_invertCullingDelegate get_invertCullingDelegateField;

		// Token: 0x0400066A RID: 1642
		private static readonly GL.set_invertCullingDelegate set_invertCullingDelegateField;

		// Token: 0x0400066B RID: 1643
		private static readonly GL.FlushDelegate FlushDelegateField;

		// Token: 0x0400066C RID: 1644
		private static readonly GL.RenderTargetBarrierDelegate RenderTargetBarrierDelegateField;

		// Token: 0x0400066D RID: 1645
		private static readonly GL.IssuePluginEventDelegate IssuePluginEventDelegateField;

		// Token: 0x0400066E RID: 1646
		private static readonly GL.SetRevertBackfacingDelegate SetRevertBackfacingDelegateField;

		// Token: 0x0400066F RID: 1647
		private static readonly GL.LoadIdentityDelegate LoadIdentityDelegateField;

		// Token: 0x04000670 RID: 1648
		private static readonly GL.LoadPixelMatrixDelegate LoadPixelMatrixDelegateField;

		// Token: 0x04000671 RID: 1649
		private static readonly GL.ClearWithSkyboxDelegate ClearWithSkyboxDelegateField;

		// Token: 0x04000672 RID: 1650
		private static readonly GL.GetWorldViewMatrix_InjectedDelegate GetWorldViewMatrix_InjectedDelegateField;

		// Token: 0x04000673 RID: 1651
		private static readonly GL.MultMatrix_InjectedDelegate MultMatrix_InjectedDelegateField;

		// Token: 0x0200020B RID: 523
		// (Invoke) Token: 0x06000AD7 RID: 2775
		private delegate void VerticesDelegate(IntPtr v, IntPtr coords, IntPtr colors, int length);

		// Token: 0x0200020C RID: 524
		// (Invoke) Token: 0x06000AD9 RID: 2777
		private delegate bool get_invertCullingDelegate();

		// Token: 0x0200020D RID: 525
		// (Invoke) Token: 0x06000ADB RID: 2779
		private delegate void set_invertCullingDelegate(bool value);

		// Token: 0x0200020E RID: 526
		// (Invoke) Token: 0x06000ADD RID: 2781
		private delegate void FlushDelegate();

		// Token: 0x0200020F RID: 527
		// (Invoke) Token: 0x06000ADF RID: 2783
		private delegate void RenderTargetBarrierDelegate();

		// Token: 0x02000210 RID: 528
		// (Invoke) Token: 0x06000AE1 RID: 2785
		private delegate void IssuePluginEventDelegate(int eventID);

		// Token: 0x02000211 RID: 529
		// (Invoke) Token: 0x06000AE3 RID: 2787
		private delegate void SetRevertBackfacingDelegate(bool revertBackFaces);

		// Token: 0x02000212 RID: 530
		// (Invoke) Token: 0x06000AE5 RID: 2789
		private delegate void LoadIdentityDelegate();

		// Token: 0x02000213 RID: 531
		// (Invoke) Token: 0x06000AE7 RID: 2791
		private delegate void LoadPixelMatrixDelegate();

		// Token: 0x02000214 RID: 532
		// (Invoke) Token: 0x06000AE9 RID: 2793
		private delegate void ClearWithSkyboxDelegate(bool clearDepth, IntPtr camera);

		// Token: 0x02000215 RID: 533
		// (Invoke) Token: 0x06000AEB RID: 2795
		private delegate void GetWorldViewMatrix_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000216 RID: 534
		// (Invoke) Token: 0x06000AED RID: 2797
		private delegate void MultMatrix_InjectedDelegate(IntPtr m);
	}
}
