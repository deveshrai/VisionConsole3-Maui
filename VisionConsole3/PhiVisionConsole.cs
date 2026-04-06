using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Microsoft.ML.OnnxRuntimeGenAI;

namespace VisionConsole1
{
    public class PhiVisionEngine : IDisposable
    {
        private readonly string _modelPath = @"C:\Users\deves\AI_Models\phi35-gpu-int4-rtn-block-32\gpu-int4-rtn-block-32";
        private readonly Config _config;
        private readonly Model _model;
        private readonly Tokenizer _tokenizer;
        private readonly MultiModalProcessor _processor;

        public PhiVisionEngine()
        {
            try
            {
                _config = new Config(_modelPath);

                // Targeting NVIDIA GPU (Device 0)
                _config.SetProviderOption("dml", "device_id", "99");

                _model = new Model(_config);
                _tokenizer = new Tokenizer(_model);
                _processor = new MultiModalProcessor(_model);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to initialize AI Engine: {ex.Message}");
            }
        }

        public void RunText(string prompt, Action<string> onTokenGenerated)
        {
            string fullPrompt = $"<|user|>\n{prompt}<|end|>\n<|assistant|>\n";
            using var sequences = _tokenizer.Encode(fullPrompt);

            using var genParams = new GeneratorParams(_model);
            genParams.SetSearchOption("max_length", 4096);

            using var generator = new Generator(_model, genParams);
            generator.AppendTokenSequences(sequences);

            while (!generator.IsDone())
            {
                generator.GenerateNextToken();
                var nextTokens = generator.GetNextTokens();
                if (nextTokens.Length > 0)
                {
                    // Trigger the callback with the decoded string
                    onTokenGenerated?.Invoke(_tokenizer.Decode(nextTokens));
                }
            }
        }

        public void RunVision(string imagePath, string prompt, Action<string> onTokenGenerated)
        {
            using var image = Images.Load([imagePath]);
            string fullPrompt = $"<|user|>\n<|image_1|>\n{prompt}<|end|>\n<|assistant|>\n";

            using var inputTensors = _processor.ProcessImages(fullPrompt, image);

            using var genParams = new GeneratorParams(_model);
            genParams.SetSearchOption("max_length", 4096);

            using var generator = new Generator(_model, genParams);
            generator.SetInputs(inputTensors);

            while (!generator.IsDone())
            {
                generator.GenerateNextToken();
                var nextTokens = generator.GetNextTokens();
                if (nextTokens.Length > 0)
                {
                    onTokenGenerated?.Invoke(_tokenizer.Decode(nextTokens));
                }
            }
        }

        public void Dispose()
        {
            _processor?.Dispose();
            _tokenizer?.Dispose();
            _model?.Dispose();
            _config?.Dispose();
        }
    }
}